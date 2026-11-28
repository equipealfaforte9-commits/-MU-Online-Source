-- Account credentials are stored independently from character data.
CREATE TABLE IF NOT EXISTS game_accounts (
    account_id UUID PRIMARY KEY,
    username VARCHAR(16) NOT NULL,
    password_hash VARCHAR(512) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT game_accounts_username_format
        CHECK (username ~ '^[a-z0-9_]{3,16}$')
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_game_accounts_username
    ON game_accounts (username);

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_game_characters_account'
    ) THEN
        ALTER TABLE game_characters
            ADD CONSTRAINT fk_game_characters_account
            FOREIGN KEY (account_id)
            REFERENCES game_accounts (account_id)
            ON DELETE CASCADE;
    END IF;
END;
$$;
