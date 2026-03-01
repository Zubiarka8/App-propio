from flask import Flask

from app.routes import home  # Importamos tus rutas

app = Flask(
    __name__,
    static_folder="app/static",
    static_url_path="/static",
    template_folder="app/templates",
)

# Incluimos las rutas de la web
app.register_blueprint(home.bp)

if __name__ == "__main__":
    app.run(host="127.0.0.1", port=8000, debug=True)