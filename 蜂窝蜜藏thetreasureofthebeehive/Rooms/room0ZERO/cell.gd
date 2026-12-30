class_name Cell
extends Node2D
@export var fired :bool = false
var flagged :bool = false
@export var openned :bool = false
var num :int =8
var shouldnum = 0
var gridpos :Vector2 = Vector2.ZERO
@export var nummode : int = 1
##1为经典。2为曼哈顿。3为切比雪夫
@onready var background: Sprite2D = $Background
@onready var number_layer: Node2D = $Background/NumberLayer
@onready var num_label: Label = $Background/NumberLayer/NumLabel
@onready var fire: Sprite2D = $Background/Fire
@onready var firebroke: Sprite2D = $Background/Fire/Firebroke
@onready var mask: TouchScreenButton = $Mask
@onready var flag: Sprite2D = $Mask/Flag
@onready var flag_error: Sprite2D = $Mask/Flag/FlagError
@onready var press_timer: Timer = $PressTimer

var skillchoosemode :bool = false



func _ready() -> void:
	mask.visible =0
	GlobalSignal.roomspawned.connect(Callable(self,"_numrefresh"))
	GlobalSignal.firebroke.connect(Callable(self,"_endshow"))
	GlobalSignal.gamewin.connect(Callable(self,"_endshow"))
	GlobalSignal.skillchoosemode.connect(Callable(func _choosemodechange():
		skillchoosemode = not(skillchoosemode)))
	visible= 0
	visible = 1
	scale = Vector2.ZERO
	modulate = Color(1,1,1,0)
	var starttween1 = create_tween().set_ignore_time_scale(1).set_parallel(1).set_ease(Tween.EASE_OUT_IN).set_trans(Tween.TRANS_QUINT)
	starttween1.tween_property(self,"scale",Vector2.ONE,0.25)
	starttween1.tween_property(self,"modulate",Color(2,2,2,1),0.25)
	await  starttween1.finished
	await get_tree().process_frame
	var starttween2 = create_tween().set_ignore_time_scale(1).set_parallel(1).set_ease(Tween.EASE_OUT_IN).set_trans(Tween.TRANS_QUINT)
	starttween2.tween_property(self,"modulate",Color(1,1,1,1),0.25)
	await  starttween2.finished
	
	await  GlobalSignal.roomspawned
	# 确保数字被刷新
	_numrefresh()
	mask.visible =1
	$Secmask.visible =0
func _numrefresh():
	if nummode == 1:
		_classicnumcount()
	elif nummode == 2:
		_manhattannumcount()
	else:
		_classicnumcount()

func _manhattannumcount():
	shouldnum = 0
	if fired:
		shouldnum = 0
		return
	var min_distance: int = 9999
	var grid_container: Node2D = get_parent()
	if not grid_container:
		print("错误：Cell没有父节点（网格容器）")
		return
	for child in grid_container.get_children():
		# 确保子节点是Cell类型且是雷格
		if child is Cell and child.fired:
			# 计算当前格子与雷格的曼哈顿距离
			# 注意：gridpos是Vector2（浮点型），需转为int再计算
			var dx: int = abs(int(gridpos.x) - int(child.gridpos.x))
			var dy: int = abs(int(gridpos.y) - int(child.gridpos.y))
			var manhattan_distance: int = dx + dy
			if manhattan_distance < min_distance:
				min_distance = manhattan_distance
	shouldnum = min_distance if min_distance != 9999 else 0
	_numdisplay(shouldnum)
##我要是叫出来了怎么办

func _classicnumcount():
	shouldnum = 0
	var directions: Array[Vector2] = [
	Vector2(-1, -1),  # 左上
	Vector2(0, -1),   # 上
	Vector2(1, -1),   # 右上
	Vector2(-1, 0),   # 左
	Vector2(1, 0),# 右
	Vector2(-1, 1),   # 左下
	Vector2(0, 1),# 下
	Vector2(1, 1) # 右下
	]
	var grid_container: Node2D = get_parent()
	if not grid_container:
		print("错误：Cell没有父节点（网格容器）")
		return
	for dir in directions:
	# 计算相邻格子的目标位置
		var target_gridpos: Vector2 = gridpos + dir
		for child in grid_container.get_children():
			if child is Cell and child.gridpos == target_gridpos:
				if child.fired:
					shouldnum += 1
					break
	_numdisplay(shouldnum)



func _numdisplay(shouldnum:int):
	num = shouldnum
	fire.visible = 1 if fired else 0 
	# 确保数字层可见
	number_layer.visible = 1
	for node in number_layer.get_children():
		node.visible = 0
	if shouldnum <= 9 and shouldnum >=0:
		if shouldnum == 0:
			$"Background/NumberLayer/0".visible = 1
			$"Background/NumberLayer/0/Empty".visible = 1 if nummode == 1 else 0
		elif shouldnum == 1:
			$"Background/NumberLayer/1".visible = 1
		elif shouldnum == 2:
			$"Background/NumberLayer/2".visible = 1
		elif shouldnum == 3:
			$"Background/NumberLayer/3".visible = 1
		elif shouldnum == 4:
			$"Background/NumberLayer/4".visible = 1
		elif shouldnum == 5:
			$"Background/NumberLayer/5".visible = 1
		elif shouldnum == 6:
			$"Background/NumberLayer/6".visible = 1
		elif shouldnum == 7:
			$"Background/NumberLayer/7".visible = 1
		elif shouldnum == 8:
			$"Background/NumberLayer/8".visible = 1
		elif shouldnum == 9:
			$"Background/NumberLayer/9".visible = 1
	else:
		$Background/NumberLayer/NumLabel.text = str(shouldnum)
		$Background/NumberLayer/NumLabel.visible = 1

var long_press :bool = false

func _on_mask_pressed() -> void:
	press_timer.start()

func _on_mask_released() -> void:
	if skillchoosemode:
		_needskill()
	else:
		if long_press:
			_flagself()
		else:
			_show()
	long_press = false

func _on_press_timer_timeout() -> void:
	if mask.is_pressed():
		long_press = 1

func _show():
	if not openned and not flagged:
		openned = 1
		_selfexpandanim()
		mask.visible = 0
		# 确保数字层可见
		number_layer.visible = 1
		if fired:
			fire.visible = 1
			firebroke.visible = 1
			GlobalSignal.firebroke.emit()
		else:
			# 确保数字被正确显示
			_numdisplay(num)
			if nummode == 1 and num == 0:
				var directions: Array[Vector2] = [
	Vector2(-1, -1),  # 左上
	Vector2(0, -1),   # 上
	Vector2(1, -1),   # 右上
	Vector2(-1, 0),   # 左
	Vector2(1, 0),# 右
	Vector2(-1, 1),   # 左下
	Vector2(0, 1),# 下
	Vector2(1, 1) # 右下
				]
				var grid_container: Node2D = get_parent()
				if not grid_container:
					print("错误：Cell没有父节点（网格容器）")
					return
				for dir in directions:
				# 计算相邻格子的目标位置
					var target_gridpos: Vector2 = gridpos + dir
					for child in grid_container.get_children():
						if child is Cell and child.gridpos == target_gridpos:
							if not child.openned:
								child._show()
				
			else:
				GlobalSignal.numopenned.emit(num)


func _needskill():
	GlobalSignal.shouldskill.emit(gridpos)


func _flagself():
	if not openned:
		flagged = 0 if flagged else 1
		GlobalSignal.flagged.emit(flagged)
		_selfexpandanim()
		flag.visible = flagged
		if fired:
			GlobalSignal.fireflagged.emit(flagged)


func _endshow():
	if not openned:
		if flagged:
			if not fired:
				flag_error.visible = 1
		else:
			if fired:
				fire.visible = 1
			openned = 1
			_outlineflash()
			mask.visible = 0





@onready var outline: Sprite2D = $Outline
var outlineanimating  = false
func _outlineflash():
	if not outlineanimating:
		outlineanimating = 1
		outline.self_modulate = Color(1,1,1,0.5)
		var tween1 = create_tween().set_ignore_time_scale(1).set_parallel(1).set_ease(Tween.EASE_OUT_IN).set_trans(Tween.TRANS_QUINT)
		tween1.tween_property(outline,"scale",4*Vector2.ONE,1)
		tween1.tween_property(outline,"self_modulate",Color(10,10,10,0),0.2).set_trans(Tween.TRANS_BACK)
		tween1.tween_property(outline,"rotation_degrees",180,0.2)
		outline.rotation_degrees = 0
		await  tween1.finished
		outlineanimating = 0


var selfexpanding  = false
func _selfexpandanim():
	if not selfexpanding :
		selfexpanding  = 1
		z_index +=1
		var colorbrfore = modulate
		var tween1 = create_tween().set_ignore_time_scale(1).set_parallel(1).set_ease(Tween.EASE_OUT).set_trans(Tween.TRANS_QUINT).set_trans(Tween.TRANS_QUINT)
		tween1.tween_property(self,"scale",2*Vector2.ONE,0.2)
		tween1.tween_property(self,"self_modulate",Color(1.7,1.7,1.7,1),0.2).set_trans(Tween.TRANS_BACK)
		await  tween1.finished
		var tween2 = create_tween().set_ignore_time_scale(1).set_parallel(1).set_ease(Tween.EASE_IN).set_trans(Tween.TRANS_QUINT).set_trans(Tween.TRANS_QUINT)
		tween2.tween_property(self,"scale",Vector2.ONE,0.2)
		tween2.tween_property(self,"self_modulate",colorbrfore,0.2).set_trans(Tween.TRANS_BACK)
		await  tween2.finished
		z_index -=1
		selfexpanding  = 0

	
