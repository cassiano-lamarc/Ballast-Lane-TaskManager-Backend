CREATE TABLE tasks (
    id UUID PRIMARY KEY,
    user_id UUID NOT NULL,
    title VARCHAR(120) NOT NULL,
    description TEXT NULL,
    due_date TIMESTAMP NOT NULL
);