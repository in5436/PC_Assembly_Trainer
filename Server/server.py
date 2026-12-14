import json
import random
from datetime import datetime, timezone
from http.server import HTTPServer, BaseHTTPRequestHandler
from pathlib import Path
from urllib.parse import urlparse

HOST = "127.0.0.1"
PORT = 8000

RESULTS_FILE = Path(__file__).parent / "training_results.jsonl"


class ApiHandler(BaseHTTPRequestHandler):

    def send_json(self, data, status=200):
        body = json.dumps(data, ensure_ascii=False).encode("utf-8")

        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        
        try:
            self.wfile.write(body)
        except (ConnectionAbortedError, ConnectionResetError, BrokenPipeError):
            pass

    def do_GET(self):
        if urlparse(self.path).path != "/api/sensors":
            self.send_json({"error": "Endpoint not found"}, 404)
            return

        sensors = {
            "cpuTemperature": random.randint(35, 75),
            "gpuTemperature": random.randint(30, 70),
            "ramUsage": random.randint(20, 85),
            "fanSpeed": random.randint(800, 1800),
            "timestamp": datetime.now(timezone.utc).isoformat()
        }

        self.send_json(sensors)

    def do_POST(self):
        if urlparse(self.path).path != "/api/training-results":
            self.send_json({"error": "Endpoint not found"}, 404)
            return

        try:
            length = int(self.headers.get("Content-Length", 0))
            body = self.rfile.read(length)
            result = json.loads(body.decode("utf-8"))

            required_fields = {
                "sessionId": str,
                "completedAtUtc": str,
                "correctAnswers": int,
                "totalQuestions": int,
                "errors": int,
                "durationSeconds": int,
                "ramInstalled": bool,
                "passed": bool
            }

            if not isinstance(result, dict) or any(
                type(result.get(key)) is not field_type
                for key, field_type in required_fields.items()
            ):
                self.send_json({"error": "Invalid training result"}, 400)
                return

            if RESULTS_FILE.exists():
                with RESULTS_FILE.open("r", encoding="utf-8") as file:
                    for line in file:
                        saved_result = json.loads(line)

                        if saved_result["sessionId"] == result["sessionId"]:
                            self.send_json({
                                "status": "success",
                                "sessionId": result["sessionId"]
                            })
                            return

            with RESULTS_FILE.open("a", encoding="utf-8") as file:
                file.write(json.dumps(result, ensure_ascii=False) + "\n")

            print("\nReceived training result:")
            print(json.dumps(result, indent=4))

            self.send_json({
                "status": "success",
                "sessionId": result["sessionId"]
            }, 201)

        except (ValueError, TypeError):
            self.send_json({"error": "Invalid JSON"}, 400)

        except OSError:
            self.send_json({"error": "Server storage error"}, 500)


if __name__ == "__main__":
    server = HTTPServer((HOST, PORT), ApiHandler)

    print(f"PC Assembly Trainer REST API")
    print(f"Server: http://{HOST}:{PORT}")
    print("Press Ctrl+C to stop the server.")

    try:
        server.serve_forever()
    except KeyboardInterrupt:
        print("\nServer stopped.")
    finally:
        server.server_close()
