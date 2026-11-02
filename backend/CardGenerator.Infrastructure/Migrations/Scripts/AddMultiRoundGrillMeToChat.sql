-- Migration script for adding multi-round Grill Me fields to chats table in production
ALTER TABLE chats ADD COLUMN IF NOT EXISTS current_round integer NOT NULL DEFAULT 1;
ALTER TABLE chats ADD COLUMN IF NOT EXISTS last_assigned_grill_me_order integer NOT NULL DEFAULT 0;
