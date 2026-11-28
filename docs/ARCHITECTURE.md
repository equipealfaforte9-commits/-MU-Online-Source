# Architecture — initial technical proposal

Status: proposal for review. This document is not evidence that the systems have been implemented.

## 1. Runtime boundaries

### 3D client
Responsible for rendering, input, camera, UI, local presentation and interpolation. It may predict cosmetic movement for responsiveness, but the server validates authoritative state.

### Dedicated game server
Owns sessions, world instances, entity state, movement validation, combat resolution, cooldowns, drops, inventory mutations and character progression. The client never decides rewards or final combat outcomes.

### Account and persistence services
Own account identity, password hashing, session/token lifecycle, character records and durable persistence. Passwords must be hashed with a modern password-hashing algorithm; never store plaintext passwords.

### Shared contracts
Versioned message schemas, identifiers, enums and validation rules shared by client and server. Network messages must be bounded, validated and rejected when malformed or incompatible.

## 2. Suggested logical modules

- Identity: registration, login, session expiry and account protection.
- Character: creation, selection, class, stats and progression.
- World: maps, zones, spawn points, portals and entity lifecycle.
- Movement: server-side speed, collision and teleport validation.
- Combat: target validation, range, cooldown, damage and death.
- Inventory: item instances, slots, equipment and ownership.
- Economy: currency and transactional item transfers.
- Social: party, guild, chat and trade.
- Operations: structured logs, metrics, moderation and backups.

Keep modules separated by explicit interfaces. Avoid a large monolithic game loop that directly mutates every subsystem.

## 3. Persistence principles

- Use database migrations from the first schema.
- Give each durable entity a stable identifier.
- Wrap currency and item transfers in database transactions.
- Add uniqueness and consistency constraints in the database.
- Define backup and restore procedures before public testing.
- Do not store live world state in a way that blocks recovery after a server restart.

## 4. Networking and security

- Use authenticated sessions and server-side authorization.
- Apply message size limits, rate limits and input validation.
- Treat all client input as untrusted.
- Prevent replay and duplicate processing for sensitive operations.
- Record audit events for trades, currency changes and administrative actions.
- Never expose database credentials or signing secrets in client builds.

## 5. Art and asset pipeline

Every asset must have source provenance and a license record. Keep editable source files where practical, export runtime formats through repeatable scripts, and define consistent scale, skeleton, naming and texture budgets. AI-generated assets must be reviewed for consistency, technical quality and licensing constraints before integration.

## 6. First vertical-slice acceptance criteria

- Two clients can connect to one development server.
- Both clients see each other's character movement with stable interpolation.
- The server rejects impossible movement and invalid combat requests.
- A monster can be spawned, attacked, defeated and respawned.
- Experience and inventory changes are server-authoritative and persist after reconnect.
- Automated tests cover authentication, movement validation, combat rules and item persistence.
- A clean checkout can build using documented steps.

## 7. Decisions still required

1. Confirm client engine and supported target platforms.
2. Confirm server runtime and hosting constraints.
3. Choose transport (for example, reliable TCP or WebSocket for initial development) and define any real-time channel only when justified.
4. Define world tick rate, entity replication and interest management.
5. Select asset formats, skeleton conventions and import pipeline.
6. Define deployment, observability and backup strategy.

Record each final decision as an Architecture Decision Record in `docs/adr/`.
