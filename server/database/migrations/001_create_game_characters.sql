-- Initial persistent character storage.
-- account_id is supplied only by trusted server-side authentication.
CREATE TABLE IF NOT EXISTS game_characters (
    character_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    account_id UUID NOT NULL,
    character_name VARCHAR(10) NOT NULL,
    character_class VARCHAR(20) NOT NULL
        CHECK (character_class IN ('dark_knight', 'dark_wizard', 'fairy_elf')),
    level INTEGER NOT NULL DEFAULT 1 CHECK (level >= 1),
    experience BIGINT NOT NULL DEFAULT 0 CHECK (experience >= 0),
    map_id INTEGER NOT NULL DEFAULT 0 CHECK (map_id >= 0),
    position_x REAL NOT NULL DEFAULT 0,
    position_y REAL NOT NULL DEFAULT 0,
    position_z REAL NOT NULL DEFAULT 0,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT game_characters_name_format
        CHECK (character_name ~ '^[A-Za-z0-9]{3,10}$')
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_game_characters_name_ci
    ON game_characters (LOWER(character_name));

CREATE INDEX IF NOT EXISTS ix_game_characters_account
    ON game_characters (account_id, created_at);
