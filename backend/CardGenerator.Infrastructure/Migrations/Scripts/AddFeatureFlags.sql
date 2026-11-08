-- Migration script for adding the feature_flags table (production).
-- Abrir o cadastro:   UPDATE feature_flags SET is_enabled = true,  updated_at = now() WHERE key = 'public-registration';
-- Fechar o cadastro:  UPDATE feature_flags SET is_enabled = false, updated_at = now() WHERE key = 'public-registration';
CREATE TABLE IF NOT EXISTS feature_flags (
    id uuid NOT NULL,
    key character varying(100) NOT NULL,
    is_enabled boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_feature_flags PRIMARY KEY (id)
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_feature_flags_key ON feature_flags (key);

INSERT INTO feature_flags (id, key, is_enabled, created_at, updated_at)
VALUES (gen_random_uuid(), 'public-registration', false, now(), now())
ON CONFLICT (key) DO NOTHING;
