CREATE TABLE IF NOT EXISTS users
(
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name       varchar(120) NOT NULL CHECK (length(trim(name)) > 0),
    email      varchar(320) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_users_email_lower ON users (lower(email));
CREATE INDEX IF NOT EXISTS ix_users_created_at_id ON users (created_at DESC, id);
CREATE INDEX IF NOT EXISTS ix_users_name_pattern ON users (name text_pattern_ops);

-- Enable pg_trgm and add GIN indexes if substring search volume warrants it:
-- CREATE EXTENSION IF NOT EXISTS pg_trgm;
-- CREATE INDEX ix_users_name_trgm ON users USING gin (name gin_trgm_ops);
-- CREATE INDEX ix_users_email_trgm ON users USING gin (email gin_trgm_ops);
