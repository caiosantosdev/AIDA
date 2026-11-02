CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE TABLE projects (
        id uuid NOT NULL,
        name character varying(200) NOT NULL,
        scope character varying(50) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_projects PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE TABLE chats (
        id uuid NOT NULL,
        project_id uuid NOT NULL,
        user_input text NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_chats PRIMARY KEY (id),
        CONSTRAINT fk_chats_projects_project_id FOREIGN KEY (project_id) REFERENCES projects (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE TABLE onboarding_sessions (
        id uuid NOT NULL,
        project_id uuid NOT NULL,
        completed_at timestamp with time zone,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_onboarding_sessions PRIMARY KEY (id),
        CONSTRAINT fk_onboarding_sessions_projects_project_id FOREIGN KEY (project_id) REFERENCES projects (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE TABLE ticket_drafts (
        id uuid NOT NULL,
        chat_id uuid NOT NULL,
        title character varying(250) NOT NULL,
        content text NOT NULL,
        is_chosen boolean NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_ticket_drafts PRIMARY KEY (id),
        CONSTRAINT fk_ticket_drafts_chats_chat_id FOREIGN KEY (chat_id) REFERENCES chats (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE TABLE onboarding_questions (
        id uuid NOT NULL,
        onboarding_session_id uuid NOT NULL,
        question_text text NOT NULL,
        answer_text text,
        project_part character varying(50) NOT NULL,
        "order" integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_onboarding_questions PRIMARY KEY (id),
        CONSTRAINT fk_onboarding_questions_onboarding_sessions_onboarding_session FOREIGN KEY (onboarding_session_id) REFERENCES onboarding_sessions (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE INDEX ix_chats_project_id ON chats (project_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE INDEX ix_onboarding_questions_onboarding_session_id ON onboarding_questions (onboarding_session_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE INDEX ix_onboarding_sessions_project_id ON onboarding_sessions (project_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    CREATE INDEX ix_ticket_drafts_chat_id ON ticket_drafts (chat_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260928224229_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260928224229_InitialCreate', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260929181408_AddChatAuditAndTicketDraftNumber') THEN
    ALTER TABLE ticket_drafts ADD ticket_number integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260929181408_AddChatAuditAndTicketDraftNumber') THEN
    ALTER TABLE chats ADD updated_at timestamp with time zone NOT NULL DEFAULT TIMESTAMPTZ '-infinity';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20260929181408_AddChatAuditAndTicketDraftNumber') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260929181408_AddChatAuditAndTicketDraftNumber', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261009113731_AddGrillMeQuestion') THEN
    CREATE TABLE grill_me_questions (
        id uuid NOT NULL,
        chat_id uuid NOT NULL,
        "order" integer NOT NULL,
        text text NOT NULL,
        reason text,
        suggested_answer text,
        answer text,
        answered_at timestamp with time zone,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_grill_me_questions PRIMARY KEY (id),
        CONSTRAINT fk_grill_me_questions_chats_chat_id FOREIGN KEY (chat_id) REFERENCES chats (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261009113731_AddGrillMeQuestion') THEN
    CREATE UNIQUE INDEX ix_grill_me_questions_chat_id_order ON grill_me_questions (chat_id, "order");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261009113731_AddGrillMeQuestion') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261009113731_AddGrillMeQuestion', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019014900_AddUserTable') THEN
    CREATE TABLE users (
        id uuid NOT NULL,
        email character varying(256) NOT NULL,
        password_hash text NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_users PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019014900_AddUserTable') THEN
    CREATE UNIQUE INDEX ix_users_email ON users (email);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019014900_AddUserTable') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261019014900_AddUserTable', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019024625_AddRefreshTokenTable') THEN
    CREATE TABLE refresh_tokens (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        token_hash character varying(128) NOT NULL,
        expires_at timestamp with time zone NOT NULL,
        revoked_at timestamp with time zone,
        replaced_by_id uuid,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_refresh_tokens PRIMARY KEY (id),
        CONSTRAINT fk_refresh_tokens_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019024625_AddRefreshTokenTable') THEN
    CREATE INDEX ix_refresh_tokens_token_hash ON refresh_tokens (token_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019024625_AddRefreshTokenTable') THEN
    CREATE INDEX ix_refresh_tokens_user_id ON refresh_tokens (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261019024625_AddRefreshTokenTable') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261019024625_AddRefreshTokenTable', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261024185936_AddProjectOwner') THEN
    ALTER TABLE projects ADD owner_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261024185936_AddProjectOwner') THEN
    CREATE INDEX ix_projects_owner_id ON projects (owner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261024185936_AddProjectOwner') THEN
    ALTER TABLE projects ADD CONSTRAINT fk_projects_users_owner_id FOREIGN KEY (owner_id) REFERENCES users (id) ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261024185936_AddProjectOwner') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261024185936_AddProjectOwner', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261102210630_AddProjectDescription') THEN
    ALTER TABLE projects ADD description text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261102210630_AddProjectDescription') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261102210630_AddProjectDescription', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261102231759_AddMultiRoundGrillMeToChat') THEN
    ALTER TABLE chats ADD current_round integer NOT NULL DEFAULT 1;
    ALTER TABLE chats ADD last_assigned_grill_me_order integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261102231759_AddMultiRoundGrillMeToChat') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261102231759_AddMultiRoundGrillMeToChat', '10.0.4');
    END IF;
END $EF$;
COMMIT;


