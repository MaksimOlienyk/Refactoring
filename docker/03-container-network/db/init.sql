CREATE TABLE products (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL,
    price_uah integer NOT NULL CHECK (price_uah >= 0)
);

INSERT INTO products (name, price_uah) VALUES
    ('Блокнот', 120),
    ('Олівець', 25),
    ('Папка', 80);
