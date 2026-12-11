import os

import psycopg
from flask import Flask, jsonify
from psycopg.rows import dict_row

app = Flask(__name__)


def connect():
    return psycopg.connect(
        host=os.environ["DB_HOST"],
        port=os.environ["DB_PORT"],
        dbname=os.environ["DB_NAME"],
        user=os.environ["DB_USER"],
        password=os.environ["DB_PASSWORD"],
        connect_timeout=2,
        row_factory=dict_row,
    )


@app.get("/products")
def list_products():
    with connect() as connection:
        rows = connection.execute(
            "SELECT id, name, price_uah FROM products ORDER BY id"
        ).fetchall()
    return jsonify(rows)


@app.get("/health")
def health():
    with connect() as connection:
        connection.execute("SELECT 1 FROM products LIMIT 1")
    return {"status": "ok"}


@app.errorhandler(psycopg.Error)
def database_error(error):
    app.logger.error("PostgreSQL request failed (%s)", type(error).__name__)
    return {"error": "Database unavailable"}, 503
