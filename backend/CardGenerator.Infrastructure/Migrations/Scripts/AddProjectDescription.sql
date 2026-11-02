-- Migration script for adding description column to projects table in production
ALTER TABLE projects ADD COLUMN IF NOT EXISTS description text;
