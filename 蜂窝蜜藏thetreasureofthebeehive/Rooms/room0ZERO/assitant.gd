extends Node2D
class_name Assitant
@onready var background: Sprite2D = $Background
@onready var modemenu: Sprite2D = $Modemenu
@onready var sprite: Sprite2D = $Sprite
@onready var button: TouchScreenButton = $TouchScreenButton
@onready var word: Label = $Label
@onready var cells_container: Node2D = $"../SquareGrid/Cells"

var skillchoosemode :bool = false
var maxskilltime :int = 3
var skilltimeleft :int = 3
var skilrange :Array[Vector2]=[Vector2.ZERO]

# 对话系统相关变量
var is_dialog_active: bool = false
var current_dialog = null
var dialog_queue: Array = []
var dialog_speed: float = 0.05  # 文字显示速度
var is_typing: bool = false
var typing_timer = null
var typing_index: int = 0
var current_text: String = ""

# 游戏模式
var nummode: int = 1  # 默认经典模式

# 对话资源
@export var assistant_diagroup: AssistantDiagroup

# 表情类型映射
var pic_type_map = {
	0: "commonpic",  # COMMON
	1: "happypic",    # HAPPY
	2: "sadpic",      # SAD
	3: "confusedpic", # CONFUSED
	4: "relevantpic"  # RELEVANT
}


func _ready() -> void:
	GlobalSignal.roomspawned.connect(func _reskilltime():
		skilltimeleft = maxskilltime
		_skilltimedisplayrefresh()
		# 每轮开始时更新nummode
		_update_nummode())
	GlobalSignal.numopenned.connect(Callable(self,"_numopennedreact"))
	GlobalSignal.shouldskill.connect(Callable(self,"_useskill"))
	GlobalSignal.firebroke.connect(Callable(self,"_on_fire_broke"))
	GlobalSignal.fireflagged.connect(Callable(self,"_on_flagged"))
	GlobalSignal.gamewin.connect(Callable(self,"_on_game_win"))
	
	# 游戏开始时显示欢迎对话
	var timer = Timer.new()
	timer.wait_time = 1.0
	timer.autostart = true
	timer.one_shot = true
	timer.timeout.connect(func():
		# 显示房间生成时的对话
		_start_dialog("room", 0)
		timer.queue_free()
	)
	add_child(timer)

func _update_nummode():
	# 从SquareGrid获取当前游戏模式
	var square_grid = get_node("../SquareGrid")
	if square_grid and square_grid.has_method("get_nummode"):
		nummode = square_grid.get_nummode()
	elif square_grid:
		# 如果SquareGrid没有get_nummode方法，直接访问变量
		nummode = square_grid.nummode
	print("更新游戏模式为：", nummode)

func _numopennedreact(num):
	# 确保只有在技能模式下才显示数字相关的对话
	if skillchoosemode:
		# 根据打开的数字触发相应对话
		var dialog_index = num
		if nummode == 1:
			# 经典模式
			if dialog_index >= 0 and dialog_index <= 9:
				_start_dialog("num", dialog_index)
		elif nummode == 2:
			# 曼哈顿模式
			if dialog_index >= 10 and dialog_index <= 19:
				_start_dialog("num", dialog_index - 10)

# 当触发地雷时调用
func _on_fire_broke():
	# 显示触发地雷时的对话
	_start_dialog("fire", 0)

# 当标记地雷时调用
func _on_flagged(is_fire: bool):
	# 根据是否标记到地雷显示不同对话
	if is_fire:
		# 标记到地雷
		_start_dialog("fire", 1)
	else:
		# 标记到非地雷
		_start_dialog("fire", 2)

# 当游戏胜利时调用
func _on_game_win():
	# 根据游戏模式显示不同的胜利对话
	if nummode == 1:
		# 经典模式胜利
		_start_dialog("room", 6)
	elif nummode == 2:
		# 曼哈顿模式胜利
		_start_dialog("room", 9)


func _useskill(targetpos:Vector2):
	if skilltimeleft >0:
		# 先计算目标格子
		var targetcells = _get_target_cells(targetpos)
		if targetcells.size() > 0:
			# 只有找到目标格子才消耗技能次数
			skilltimeleft-=1
			# 使用 _skilltimedisplayrefresh 确保只在技能模式下显示次数
			_skilltimedisplayrefresh()
			_showskill(targetcells)
		else:
			# 未找到目标格子，不消耗技能次数
			print("技能使用失败：未找到目标格子")
			# 退出技能选择模式
			skillchoosemode = 0
			_skilltimedisplayrefresh()
			GlobalSignal.skillchoosemode.emit()
	else:
		skillchoosemode = 0
		_skilltimedisplayrefresh()
		GlobalSignal.skillchoosemode.emit()

func _get_target_cells(targetpos:Vector2) -> Array[Cell]:
	var targetcells:Array[Cell]=[]
	for child in cells_container.get_children():
		var thiscell:Cell
		if child is Cell:
			thiscell = child
			for dir in skilrange:
				# 计算相邻格子的目标位置
				var target_gridpos: Vector2 = targetpos + dir
				# 使用近似匹配，允许微小的浮点误差
				if abs(thiscell.gridpos.x - target_gridpos.x) < 0.1 and abs(thiscell.gridpos.y - target_gridpos.y) < 0.1:
					targetcells.append(thiscell)
	return targetcells
func _showskill(targetcells:Array[Cell]):
	for thiscell in targetcells:
		# 只处理未打开的格子
		if not thiscell.openned:
			if thiscell.fired:
				# 有雷的格子：标记它
				thiscell._flagself()
			else:
				# 没有雷的格子：显示它
				thiscell._show()
	# 处理完所有格子后再退出技能选择模式
	skillchoosemode = 0
					
func _on_skill_button_released() -> void:
	if not skillchoosemode:
		skillchoosemode = 1
		_skilltimedisplayrefresh()
		GlobalSignal.skillchoosemode.emit()
	else:
		skillchoosemode = 0
		_skilltimedisplayrefresh()
		GlobalSignal.skillchoosemode.emit()
func _skilltimedisplayrefresh():
	if skillchoosemode and skilltimeleft > 0:
		$SkillButton/Label.text =str(skilltimeleft)
	else:
		$SkillButton/Label.text =""

# 开始对话
func _start_dialog(dialog_type: String, dialog_index: int):
	if is_dialog_active:
		# 如果已有对话正在进行，将新对话加入队列
		dialog_queue.append({"type": dialog_type, "index": dialog_index})
		return
	
	# 根据对话类型获取对话内容
	var dialog = null
	match dialog_type:
		"num":
			if assistant_diagroup and assistant_diagroup.NumDias.size() > dialog_index:
				dialog = assistant_diagroup.NumDias[dialog_index]
		"fire":
			if assistant_diagroup and assistant_diagroup.FireDias.size() > dialog_index:
				dialog = assistant_diagroup.FireDias[dialog_index]
		"room":
			if assistant_diagroup and assistant_diagroup.RoomDias.size() > dialog_index:
				dialog = assistant_diagroup.RoomDias[dialog_index]
		_:
			# 默认对话
			dialog = AssistantDia.new()
			dialog.words = "抱歉，对话内容不存在。"
	
	# 如果没有找到对话（assistant_diagroup为null或索引超出范围），创建默认对话
	if not dialog:
		dialog = AssistantDia.new()
		dialog.words = "..."
	
	current_dialog = dialog
	is_dialog_active = true
	word.visible = true
	
	# 确保word节点可见且位置正确
	word.position = Vector2(20, 20)
	word.size = Vector2(100, 50)
	word.autowrap_mode = 3
	
	# 设置表情
	if assistant_diagroup and assistant_diagroup.Pics:
		var pic_type = pic_type_map.get(dialog.pic, "commonpic")
		var pic_texture = assistant_diagroup.Pics.get(pic_type)
		if pic_texture:
			sprite.texture = pic_texture
	
	# 确保对话内容不为空
	var dialog_text = dialog.words if dialog.words else "..."
	# 开始打字效果
	start_typing(dialog_text)

# 开始打字效果
func start_typing(text: String):
	is_typing = true
	typing_index = 0
	current_text = text
	word.text = ""
	
	# 创建打字计时器
	if typing_timer:
		typing_timer.queue_free()
	
	typing_timer = Timer.new()
	typing_timer.wait_time = dialog_speed
	typing_timer.autostart = true
	typing_timer.timeout.connect(func():
		if typing_index < current_text.length():
			word.text += current_text[typing_index]
			typing_index += 1
		else:
			# 打字完成
			is_typing = false
			typing_timer.queue_free()
			typing_timer = null
	)
	add_child(typing_timer)

# 结束对话
func _end_dialog():
	is_dialog_active = false
	word.visible = false
	word.text = ""
	
	# 清理打字计时器
	if typing_timer:
		typing_timer.queue_free()
		typing_timer = null
	
	# 处理对话队列
	if dialog_queue.size() > 0:
		var next_dialog = dialog_queue.pop_front()
		_start_dialog(next_dialog.type, next_dialog.index)

# 处理按钮点击
func _on_button_released():
	if is_dialog_active:
		if is_typing:
			# 跳过打字效果，直接显示完整文本
			is_typing = false
			if typing_timer:
				typing_timer.queue_free()
				typing_timer = null
			word.text = current_text
		else:
			# 结束当前对话
			_end_dialog()

# 处理用户输入
func _process(delta):
	if is_dialog_active:
		# 检测鼠标点击或触摸
		if Input.is_action_just_pressed("ui_accept") or Input.is_action_just_pressed("mouse_left"):
			if is_typing:
				# 跳过打字效果，直接显示完整文本
				is_typing = false
				if typing_timer:
					typing_timer.queue_free()
					typing_timer = null
				word.text = current_text
			else:
				# 结束当前对话
				_end_dialog()
