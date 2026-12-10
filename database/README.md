# Database scripts

Apply numbered SQL files in order with `psql` or your PostgreSQL migration runner. `001_create_users.sql` is safe to reapply. The unique index treats email addresses case-insensitively. For high-volume substring search, enable `pg_trgm` and apply the optional indexes in the script.
