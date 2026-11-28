extends Node3D

const DEFAULT_SERVER := "ws://127.0.0.1:8080/ws"
const MOVE_STEP := 1.0

var socket := WebSocketPeer.new()
var connected := false
var own_id := ""
var own_x := 0.0
var own_y := 0.0
var avatars: Dictionary = {}

var server_input: LineEdit
var chat_input: LineEdit
var log_label: Label
var status_label: Label
var position_label: Label

func _ready() -> void:
	_build_world()
	_build_interface()
	_log("Cliente 3D de teste iniciado. Informe o endereço do servidor.")

func _process(_delta: float) -> void:
	var state := socket.get_ready_state()
	if state == WebSocketPeer.STATE_CLOSED:
		if connected:
			connected = false
			status_label.text = "Desconectado"
			_log("Conexão encerrada.")
		return
	socket.poll()
	state = socket.get_ready_state()
	if state == WebSocketPeer.STATE_OPEN:
		while socket.get_available_packet_count() > 0:
			var packet := socket.get_packet().get_string_from_utf8()
			_handle_server_message(packet)
	elif state == WebSocketPeer.STATE_CLOSING:
		status_label.text = "Desconectando..."

func _build_world() -> void:
	var environment := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color("#101b2b")
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color("#a9c5e8")
	env.ambient_light_energy = 0.65
	environment.environment = env
	add_child(environment)

	var ground := MeshInstance3D.new()
	var plane := PlaneMesh.new()
	plane.size = Vector2(100, 100)
	ground.mesh = plane
	var ground_material := StandardMaterial3D.new()
	ground_material.albedo_color = Color("#263b36")
	ground_material.roughness = 1.0
	ground.material_override = ground_material
	add_child(ground)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-55, -25, 0)
	sun.light_energy = 1.15
	add_child(sun)

	var camera := Camera3D.new()
	camera.position = Vector3(0, 15, 17)
	camera.look_at(Vector3.ZERO, Vector3.UP)
	camera.current = true
	add_child(camera)

func _build_interface() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)

	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	layer.add_child(root)

	var top := PanelContainer.new()
	top.set_anchors_preset(Control.PRESET_TOP_WIDE)
	top.offset_left = 14
	top.offset_top = 14
	top.offset_right = -14
	top.offset_bottom = 112
	root.add_child(top)

	var top_box := VBoxContainer.new()
	top.add_child(top_box)

	var title := Label.new()
	title.text = "MU ONLINE  /  CLIENTE 3D DE TESTE"
	title.add_theme_font_size_override("font_size", 18)
	top_box.add_child(title)

	var connection_row := HBoxContainer.new()
	top_box.add_child(connection_row)

	server_input = LineEdit.new()
	server_input.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	server_input.text = DEFAULT_SERVER
	server_input.placeholder_text = "ws://endereco-do-servidor:8080/ws"
	connection_row.add_child(server_input)

	var connect_button := Button.new()
	connect_button.text = "Conectar"
	connect_button.pressed.connect(_connect_to_server)
	connection_row.add_child(connect_button)

	status_label = Label.new()
	status_label.text = "Desconectado"
	top_box.add_child(status_label)

	var bottom := PanelContainer.new()
	bottom.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
	bottom.offset_left = 14
	bottom.offset_top = -190
	bottom.offset_right = -14
	bottom.offset_bottom = -14
	root.add_child(bottom)

	var bottom_box := VBoxContainer.new()
	bottom.add_child(bottom_box)

	position_label = Label.new()
	position_label.text = "Posição: (0, 0)"
	bottom_box.add_child(position_label)

	var controls_row := HBoxContainer.new()
	bottom_box.add_child(controls_row)

	var directions := GridContainer.new()
	directions.columns = 3
	directions.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	controls_row.add_child(directions)
	_add_direction_button(directions, "", Vector2i.ZERO, true)
	_add_direction_button(directions, "▲", Vector2i(0, 1))
	_add_direction_button(directions, "", Vector2i.ZERO, true)
	_add_direction_button(directions, "◀", Vector2i(-1, 0))
	_add_direction_button(directions, "●", Vector2i.ZERO)
	_add_direction_button(directions, "▶", Vector2i(1, 0))
	_add_direction_button(directions, "", Vector2i.ZERO, true)
	_add_direction_button(directions, "▼", Vector2i(0, -1))
	_add_direction_button(directions, "", Vector2i.ZERO, true)

	var chat_box := VBoxContainer.new()
	chat_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	controls_row.add_child(chat_box)

	chat_input = LineEdit.new()
	chat_input.placeholder_text = "Mensagem no chat..."
	chat_input.text_submitted.connect(_send_chat)
	chat_box.add_child(chat_input)

	var send_button := Button.new()
	send_button.text = "Enviar chat"
	send_button.pressed.connect(func() -> void: _send_chat(chat_input.text))
	chat_box.add_child(send_button)

	log_label = Label.new()
	log_label.text = "Aguardando conexão..."
	log_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	log_label.custom_minimum_size = Vector2(0, 42)
	bottom_box.add_child(log_label)

func _add_direction_button(parent: GridContainer, caption: String, direction: Vector2i, blank := false) -> void:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(48, 42)
	button.disabled = blank
	button.pressed.connect(func() -> void: _send_move(direction.x, direction.y))
	parent.add_child(button)

func _connect_to_server() -> void:
	if connected:
		_log("Já existe uma conexão ativa.")
		return
	var address := server_input.text.strip_edges()
	if address.is_empty():
		_log("Informe o endereço WebSocket do servidor.")
		return
	socket = WebSocketPeer.new()
	var error := socket.connect_to_url(address)
	if error != OK:
		_log("Não foi possível iniciar a conexão. Código: %s" % error)
		return
	status_label.text = "Conectando..."
	_log("Conectando a %s" % address)

func _send_move(dx: int, dy: int) -> void:
	if not connected:
		_log("Conecte-se ao servidor antes de movimentar.")
		return
	if dx == 0 and dy == 0:
		return
	var target_x := own_x + float(dx) * MOVE_STEP
	var target_y := own_y + float(dy) * MOVE_STEP
	var payload := {"type": "move", "x": target_x, "y": target_y}
	var error := socket.send_text(JSON.stringify(payload))
	if error != OK:
		_log("Falha ao enviar movimento.")

func _send_chat(value: String) -> void:
	var message := value.strip_edges()
	if message.is_empty():
		return
	if not connected:
		_log("Conecte-se ao servidor para usar o chat.")
		return
	var error := socket.send_text(JSON.stringify({"type": "chat", "text": message}))
	if error != OK:
		_log("Falha ao enviar mensagem.")
	chat_input.clear()

func _handle_server_message(raw: String) -> void:
	var parsed: Variant = JSON.parse_string(raw)
	if not parsed is Dictionary:
		_log("O servidor enviou uma mensagem inválida.")
		return
	var data: Dictionary = parsed
	var message_type := str(data.get("type", ""))

	if message_type == "joined":
		var player: Dictionary = data.get("player", {})
		own_id = str(player.get("id", ""))
		own_x = float(player.get("x", 0))
		own_y = float(player.get("y", 0))
		connected = true
		status_label.text = "Conectado como %s" % str(player.get("name", "Aventureiro"))
		_upsert_avatar(player)
		_log("Entrada confirmada no mundo de testes.")
	elif message_type == "world_state":
		var world_players: Array = data.get("players", [])
		for world_player in world_players:
			if world_player is Dictionary:
				_upsert_avatar(world_player)
	elif message_type == "player_moved":
		var player: Dictionary = data.get("player", {})
		_upsert_avatar(player)
	elif message_type == "player_left":
		var player: Dictionary = data.get("player", {})
		var departed_id := str(player.get("id", ""))
		if avatars.has(departed_id):
			avatars[departed_id].queue_free()
			avatars.erase(departed_id)
	elif message_type == "chat":
		var player: Dictionary = data.get("player", {})
		_log("%s: %s" % [str(player.get("name", "Jogador")), str(data.get("message", ""))])
	elif message_type == "system":
		_log("[Mundo] %s" % str(data.get("message", "")))
	elif message_type == "error":
		_log("[Servidor] %s" % str(data.get("message", "Erro desconhecido")))

func _upsert_avatar(player: Dictionary) -> void:
	var player_id := str(player.get("id", ""))
	if player_id.is_empty():
		return
	if player_id == own_id:
		own_x = float(player.get("x", 0))
		own_y = float(player.get("y", 0))
		position_label.text = "Posição: (%.0f, %.0f)" % [own_x, own_y]
	if not avatars.has(player_id):
		var avatar := Node3D.new()
		avatar.name = "Player_" + player_id
		var body := MeshInstance3D.new()
		var capsule := CapsuleMesh.new()
		capsule.radius = 0.42
		capsule.height = 1.8
		body.mesh = capsule
		var material := StandardMaterial3D.new()
		material.albedo_color = Color("#45b9ed") if player_id == own_id else Color("#e5bd65")
		body.material_override = material
		avatar.add_child(body)
		_add_equipment_visuals(avatar, player_id)
		var label := Label3D.new()
		label.text = str(player.get("name", "Aventureiro"))
		label.position = Vector3(0, 1.35, 0)
		label.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		label.font_size = 32
		avatar.add_child(label)
		add_child(avatar)
		avatars[player_id] = avatar
	var current: Node3D = avatars[player_id]
	current.position = Vector3(float(player.get("x", 0)), 0.95, float(player.get("y", 0)))

func _log(message: String) -> void:
	if log_label == null:
		print(message)
		return
	log_label.text = (log_label.text + "
" + message).strip_edges()


# Equipamentos procedurais temporários para validar silhueta e escala.
# Serão substituídos por modelos/texturas originais após conversão e auditoria dos assets.
func _add_equipment_visuals(avatar: Node3D, player_id: String) -> void:
	var gold := StandardMaterial3D.new()
	gold.albedo_color = Color("#c99a3d")
	gold.metallic = 0.72
	gold.roughness = 0.28
	var gold_light := StandardMaterial3D.new()
	gold_light.albedo_color = Color("#f2d27a")
	gold_light.metallic = 0.55
	var blue := StandardMaterial3D.new()
	blue.albedo_color = Color("#238be8")
	blue.metallic = 0.35
	blue.roughness = 0.3
	var dark := StandardMaterial3D.new()
	dark.albedo_color = Color("#24364e")
	# Peitoral dourado sobre o corpo-base.
	var chest := MeshInstance3D.new()
	var chest_mesh := SphereMesh.new()
	chest_mesh.radius = 0.48
	chest_mesh.height = 0.78
	chest.mesh = chest_mesh
	chest.scale = Vector3(1.0, 0.82, 0.72)
	chest.position = Vector3(0, 0.08, -0.035)
	chest.material_override = gold
	avatar.add_child(chest)
	# Ombreiras.
	for side in [-1.0, 1.0]:
		var shoulder := MeshInstance3D.new()
		var shoulder_mesh := SphereMesh.new()
		shoulder_mesh.radius = 0.23
		shoulder.mesh = shoulder_mesh
		shoulder.position = Vector3(side * 0.43, 0.48, 0)
		shoulder.material_override = gold_light
		avatar.add_child(shoulder)
	# Elmo simples com crista azul.
	var helmet := MeshInstance3D.new()
	var helmet_mesh := SphereMesh.new()
	helmet_mesh.radius = 0.29
	helmet.mesh = helmet_mesh
	helmet.position = Vector3(0, 0.94, 0)
	helmet.material_override = gold
	avatar.add_child(helmet)
	var crest := MeshInstance3D.new()
	var crest_mesh := BoxMesh.new()
	crest_mesh.size = Vector3(0.10, 0.34, 0.12)
	crest.mesh = crest_mesh
	crest.position = Vector3(0, 1.22, -0.02)
	crest.material_override = blue
	avatar.add_child(crest)
	# Asas azuis em duas camadas de penas, espelhadas nas costas.
	for side in [-1.0, 1.0]:
		var wing_root := Node3D.new()
		wing_root.position = Vector3(side * 0.34, 0.48, 0.27)
		avatar.add_child(wing_root)
		for feather_index in range(5):
			var feather := MeshInstance3D.new()
			var feather_mesh := CapsuleMesh.new()
			feather_mesh.radius = 0.105
			feather_mesh.height = 0.78 - float(feather_index) * 0.075
			feather.mesh = feather_mesh
			var spread := float(feather_index) * 0.19
			feather.position = Vector3(side * (0.22 + spread), 0.12 + spread * 0.55, 0)
			feather.rotation.z = side * deg_to_rad(-38.0 + float(feather_index) * 5.0)
			feather.material_override = blue
			wing_root.add_child(feather)
		# Filete luminoso interno da asa.
		var inner := MeshInstance3D.new()
		var inner_mesh := BoxMesh.new()
		inner_mesh.size = Vector3(0.09, 0.92, 0.08)
		inner.mesh = inner_mesh
		inner.position = Vector3(side * 0.23, 0.24, -0.035)
		inner.rotation.z = side * deg_to_rad(-32)
		inner.material_override = gold_light
		wing_root.add_child(inner)
	# Espada e escudo visíveis nas laterais do personagem.
	var sword := Node3D.new()
	sword.position = Vector3(0.57, 0.05, 0.02)
	sword.rotation.z = deg_to_rad(-24)
	avatar.add_child(sword)
	var blade := MeshInstance3D.new()
	var blade_mesh := BoxMesh.new()
	blade_mesh.size = Vector3(0.105, 0.92, 0.055)
	blade.mesh = blade_mesh
	blade.position.y = 0.48
	blade.material_override = gold_light
	sword.add_child(blade)
	var grip := MeshInstance3D.new()
	var grip_mesh := BoxMesh.new()
	grip_mesh.size = Vector3(0.13, 0.25, 0.10)
	grip.mesh = grip_mesh
	grip.position.y = -0.08
	grip.material_override = dark
	sword.add_child(grip)
	var shield := MeshInstance3D.new()
	var shield_mesh := SphereMesh.new()
	shield_mesh.radius = 0.34
	shield.mesh = shield_mesh
	shield.scale = Vector3(0.72, 1.0, 0.25)
	shield.position = Vector3(-0.58, 0.12, 0.12)
	shield.material_override = blue
	avatar.add_child(shield)
