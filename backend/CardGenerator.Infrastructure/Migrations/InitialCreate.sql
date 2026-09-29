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

