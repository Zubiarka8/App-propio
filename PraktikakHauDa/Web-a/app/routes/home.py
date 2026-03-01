from flask import Blueprint, render_template, request

bp = Blueprint("home", __name__)


@bp.route("/", methods=["GET"])
def index():
    return render_template("index.html", request=request)
