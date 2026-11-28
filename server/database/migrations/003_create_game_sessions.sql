-- Store only SHA-256 token digests; raw bearer tokens are never persisted.
CREATE TABLE IF NOT EXISTS game_sessions (
    session_id UUID PRIMARY KEY,
    account_id UUID NOT NULL REFERENCES game_accounts(account_id) ON DELETE CASCADE,
    token_digest CHAR(64) NOT NULL UNIQUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    expires_at TIMESTAMPTZ NOT NULL,
    revoked_at TIMESTAMPTZ NULL,
    CONSTRAINT game_sessions_expiry_after_creation CHECK (expires_at > created_at)
);

CREATE INDEX IF NOT EXISTS ix_game_sessions_account_active
    ON game_sessions (account_id, expires_at)
    WHERE revoked_at IS NULL;

CREATE INDEX IF NOT EXISTS ix_game_sessions_expiry
    ON game_sessions (expires_at);
