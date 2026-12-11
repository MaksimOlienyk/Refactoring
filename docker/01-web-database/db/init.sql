CREATE TABLE users (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL,
    email text NOT NULL UNIQUE
);

INSERT INTO users (name, email) VALUES
    ('Ivan', 'ivan@example.com'),
    ('Olga', 'olga@example.com'),
    ('Stepan', 'stepan@example.com');
