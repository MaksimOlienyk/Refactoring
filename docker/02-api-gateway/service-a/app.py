from flask import Flask

app = Flask(__name__)


@app.get("/info")
def info():
    return {"service": "service-a", "status": "ok"}


@app.get("/health")
def health():
    return {"status": "ok"}
