-- Instalação completa (PostgreSQL)
-- Executa schema + triggers (opcional/diferencial) + seed de usuários.
-- Recomendado executar em um banco vazio.

-- =============================================================
-- 01 - Schema (tabelas, constraints e índices)
-- =============================================================

begin;

create table if not exists usuarios (
	id              serial primary key,
	nome            varchar(120) not null,
	login           varchar(60) not null,
	senha_hash      varchar(200) not null,
	ativo           boolean not null default true,
	data_cadastro   timestamp not null default now(),
	constraint uq_usuarios_login unique (login)
);

create table if not exists clientes (
	id              serial primary key,
	nome            varchar(200) not null,
	documento       varchar(30) not null,
	tipo            smallint not null, -- 0 = Física, 1 = Jurídica (conforme enum ClienteTipo)
	email           varchar(200) null,
	telefone        varchar(40) null,
	data_cadastro   timestamp not null default now(),
	ativo           boolean not null default true,
	constraint uq_clientes_documento unique (documento),
	constraint ck_clientes_tipo check (tipo in (0, 1))
);

create table if not exists servicos (
	id                  serial primary key,
	nome                varchar(200) not null,
	valor_base          numeric(18,2) not null,
	percentual_imposto  numeric(9,4) not null,
	ativo               boolean not null default true,
	constraint ck_servicos_valor_base check (valor_base > 0),
	constraint ck_servicos_percentual_imposto check (percentual_imposto >= 0 and percentual_imposto <= 100)
);

create table if not exists ordens_servico (
	id              serial primary key,
	cliente_id      int not null,
	data_abertura   timestamp not null,
	data_conclusao  timestamp null,
	status          smallint not null, -- conforme enum OrdemServicoStatus
	observacao      text null,
	valor_total     numeric(18,2) not null default 0,
	versao          int not null default 1,

	constraint fk_os_cliente foreign key (cliente_id) references clientes(id) on delete restrict,
	constraint ck_os_valor_total check (valor_total >= 0)
);

create table if not exists ordens_servico_itens (
	id                          serial primary key,
	ordem_servico_id            int not null,
	servico_id                  int not null,
	quantidade                  int not null,
	valor_unitario              numeric(18,2) not null,
	percentual_imposto_aplicado numeric(9,4) not null,
	valor_total_item            numeric(18,2) not null,

	constraint fk_os_item_os foreign key (ordem_servico_id) references ordens_servico(id) on delete cascade,
	constraint fk_os_item_servico foreign key (servico_id) references servicos(id) on delete restrict,
	constraint ck_os_itens_qtd check (quantidade > 0),
	constraint ck_os_itens_valor_unitario check (valor_unitario > 0),
	constraint ck_os_itens_percentual_imposto check (percentual_imposto_aplicado >= 0 and percentual_imposto_aplicado <= 100),
	constraint ck_os_itens_valor_total_item check (valor_total_item >= 0)
);

create table if not exists ordens_servico_status_historico (
	id              serial primary key,
	ordem_servico_id int not null,
	status          smallint not null,
	data_hora       timestamp not null default now(),
	usuario_id      int not null,
	observacao      text null,

	constraint fk_os_hist_os foreign key (ordem_servico_id) references ordens_servico(id) on delete cascade,
	constraint fk_os_hist_usuario foreign key (usuario_id) references usuarios(id) on delete restrict
);

create table if not exists auditoria_registros (
	id              serial primary key,
	entidade        varchar(80) not null,
	id_registro     int not null,
	operacao        varchar(10) not null, -- INSERT/UPDATE/DELETE
	data_hora       timestamp not null default now(),
	usuario_id      int not null,
	snapshot_json   jsonb not null,

	constraint fk_auditoria_usuario foreign key (usuario_id) references usuarios(id) on delete restrict,
	constraint ck_auditoria_operacao check (operacao in ('INSERT','UPDATE','DELETE'))
);

-- Índices requeridos
create index if not exists ix_clientes_documento on clientes(documento);

create index if not exists ix_os_data_abertura on ordens_servico(data_abertura);
create index if not exists ix_os_status on ordens_servico(status);
create index if not exists ix_os_cliente_id on ordens_servico(cliente_id);

-- Índices auxiliares para performance
create index if not exists ix_os_itens_ordem_servico_id on ordens_servico_itens(ordem_servico_id);
create index if not exists ix_os_hist_ordem_servico_id on ordens_servico_status_historico(ordens_servico_id);
create index if not exists ix_auditoria_entidade_idregistro on auditoria_registros(entidade, id_registro, data_hora desc);

commit;

-- =============================================================
-- 02 - Auditoria via triggers (opcional / diferencial)
-- =============================================================

begin;

create or replace function fn_get_usuario_id() returns int
language plpgsql
as $$
declare
	v text;
begin
	v := current_setting('app.usuario_id', true);
	if v is null or length(trim(v)) = 0 then
		return 0;
	end if;
	return v::int;
exception when others then
	return 0;
end;
$$;

create or replace function fn_auditoria_generic() returns trigger
language plpgsql
as $$
declare
	v_usuario_id int;
	v_operacao varchar(10);
	v_entidade varchar(80);
	v_id_registro int;
	v_snapshot jsonb;
begin
	v_usuario_id := fn_get_usuario_id();

	v_entidade := TG_TABLE_NAME;

	if (TG_OP = 'INSERT') then
		v_operacao := 'INSERT';
		v_snapshot := to_jsonb(NEW);
		v_id_registro := NEW.id;
	elsif (TG_OP = 'UPDATE') then
		v_operacao := 'UPDATE';
		v_snapshot := to_jsonb(NEW);
		v_id_registro := NEW.id;
	elsif (TG_OP = 'DELETE') then
		v_operacao := 'DELETE';
		v_snapshot := to_jsonb(OLD);
		v_id_registro := OLD.id;
	end if;

	insert into auditoria_registros (entidade, id_registro, operacao, data_hora, usuario_id, snapshot_json)
	values (v_entidade, v_id_registro, v_operacao, now(), v_usuario_id, v_snapshot);

	if (TG_OP = 'DELETE') then
		return OLD;
	end if;

	return NEW;
end;
$$;

drop trigger if exists trg_aud_os on ordens_servico;
create trigger trg_aud_os
after insert or update or delete on ordens_servico
for each row execute procedure fn_auditoria_generic();

drop trigger if exists trg_aud_os_itens on ordens_servico_itens;
create trigger trg_aud_os_itens
after insert or update or delete on ordens_servico_itens
for each row execute procedure fn_auditoria_generic();

commit;

-- =============================================================
-- 03 - Seed de usuários
-- =============================================================

begin;

create extension if not exists pgcrypto;

insert into usuarios (nome, login, senha_hash, ativo)
values
	('Administrador', 'admin', encode(digest('admin', 'sha256'), 'hex'), true),
	('Operador', 'operador', encode(digest('123', 'sha256'), 'hex'), true)
on conflict (login) do update
set nome = excluded.nome,
	senha_hash = excluded.senha_hash,
	ativo = excluded.ativo;

commit;
