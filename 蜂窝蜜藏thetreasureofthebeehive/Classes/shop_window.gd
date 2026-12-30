extends Node2D
class_name CellSkillShop

var nodir :Array[Vector2]
var tounlockdirs_1 :Array[Vector2]
var tounlockdirs_2 :Array[Vector2]
var unlockeddirs :Array[Vector2] =[Vector2.ZERO]

@onready var tounlockdirs_1_displayer: DirectionsDisplayer = $Board/Sprite2D/左解锁
@onready var tounlockdirs_2_displayer: DirectionsDisplayer = $Board/Sprite2D/右解锁
@onready var unlockeddirs_displayer: DirectionsDisplayer = $Board/Sprite2D2/范围

var couldshop:bool = false
var hiding:bool = false

##rare

var leftpoint : int = 0
var rightpoint:int= 0

var fourdirections: Array[Vector2] = [
Vector2(0, -1),   # 上
Vector2(-1, 0),   # 左
Vector2(1, 0),# 右
Vector2(0, 1),# 下
]
var fourdirections45angle: Array[Vector2] = [
Vector2(-1, -1),  # 左上
Vector2(1, -1),   # 右上
Vector2(-1, 1),   # 左下
Vector2(1, 1) # 右下
]
var twicefourdirections: Array[Vector2] = [
Vector2(0, -2),   # 上
Vector2(-2, 0),   # 左
Vector2(2, 0),# 右
Vector2(0, 2),# 下
]
var twicefourdirections45angle: Array[Vector2] = [
Vector2(-2, -2),  # 左上
Vector2(2, -2),   # 右上
Vector2(-2, 2),   # 左下
Vector2(2, 2) # 右下
]

var horsedirectionright: Array[Vector2] = [
Vector2(-1, -2),  # 左上
Vector2(2, -1),   # 右上
Vector2(-2, 1),   # 左下
Vector2(1, 2) # 右下
]
var horsedirectionleft: Array[Vector2] = [
Vector2(-2, -1),  # 左上
Vector2(1, -2),   # 右上
Vector2(-1, 2),   # 左下
Vector2(2, 1) # 右下
]
var directionleft: Array[Vector2] = [
Vector2(-1, -1),
Vector2(-1, 0),
Vector2(-1, 1),
Vector2(-2, 0)
]
var directionright: Array[Vector2] = [
Vector2(1, -1),
Vector2(1, 0),
Vector2(1, 1),
Vector2(2, 0)
]
var directionup: Array[Vector2] = [
Vector2(-1, -1),
Vector2(0, -1),
Vector2(1, -1),
Vector2(0, -2)
]
var directiondown: Array[Vector2] = [
Vector2(1, 1),
Vector2(0,1),
Vector2(-1, 1),
Vector2(0,2)
]


##低调的黑客

var raredirs:Array[Array]

func _ready() -> void:
	visible = 1
	$"Board/Sprite2D/右解锁".modulate = Color.WHITE*0.5
	$"Board/Sprite2D/左解锁".modulate = Color.WHITE*0.5
	$Board/Sprite2D/Optionleft.modulate = Color.WHITE*0.5
	$Board/Sprite2D/Optionright.modulate = Color.WHITE*0.5
	position.y = -500
	hiding =1
	raredirs.append(fourdirections) 
	raredirs.append(fourdirections45angle) 
	raredirs.append(horsedirectionleft) 
	raredirs.append(horsedirectionright) 
	raredirs.append(twicefourdirections) 
	raredirs.append(twicefourdirections45angle) 
	raredirs.append(directionleft) 
	raredirs.append(directionright) 
	raredirs.append(directionup) 
	raredirs.append(directiondown) 

func _hideandshow():
	if hiding:
		hiding = 0
		var tween0 = create_tween().set_parallel(true).set_ignore_time_scale(true).set_ease(Tween.EASE_IN_OUT).set_trans(Tween.TRANS_QUINT).set_trans(Tween.TRANS_SPRING)
		tween0.tween_property(self,"position",Vector2.ZERO,1)
		await tween0.finished
		GlobalSignal.shophide.emit(hiding)
		await get_tree().create_timer(0.5,1,0,1).timeout
		_newtounlock()
	else:
		hiding = 1
		var tween0 = create_tween().set_parallel(true).set_ignore_time_scale(true).set_ease(Tween.EASE_IN_OUT).set_trans(Tween.TRANS_QUINT).set_trans(Tween.TRANS_SPRING)
		tween0.tween_property(self,"position",Vector2(-500,0),1)
		await tween0.finished
		GlobalSignal.shophide.emit(hiding)



func _newtounlock():
	$"Board/Sprite2D/右解锁".modulate = Color.WHITE
	$"Board/Sprite2D/左解锁".modulate = Color.WHITE
	$Board/Sprite2D/Optionleft.modulate = Color.WHITE
	$Board/Sprite2D/Optionright.modulate = Color.WHITE
	tounlockdirs_1.clear()
	tounlockdirs_2.clear()
	var dir0 = Vector2((randi_range(-3,3)),(randi_range(-3,3)))
	var dir1 = Vector2((randi_range(-3,3)),(randi_range(-3,3)))
	var point0 = randi_range(1,1000)
	if point0 > 50:
		while dir0 in unlockeddirs:
			dir0  = Vector2((randi_range(-3,3)),(randi_range(-3,3)))
		tounlockdirs_1.append(dir0)
	else:
		tounlockdirs_1.append_array(raredirs[randi_range(0,raredirs.size()-1)])
	var point1 = randi_range(1,1111)
	if point1 > 51:
		while dir1 in unlockeddirs or dir1 == dir0:
			dir1  = Vector2((randi_range(-3,3)),(randi_range(-3,3)))
		tounlockdirs_2.append(dir1)
	else:
		tounlockdirs_2.append_array(raredirs[randi_range(0,raredirs.size()-1)])
	tounlockdirs_1_displayer._display(tounlockdirs_1)
	tounlockdirs_2_displayer._display(tounlockdirs_2)
	couldshop = 1



func _acceptdirs(dirs:Array[Vector2]):
	unlockeddirs.append_array(dirs)
	_refreshunlock()



func _refreshunlock():
	$"../Board/Assitant".skilrange = unlockeddirs
	$"Board/Sprite2D2/总格子数".text = str(unlockeddirs.size())
	unlockeddirs_displayer._display(unlockeddirs)
	tounlockdirs_1_displayer._display(nodir)
	tounlockdirs_2_displayer._display(nodir)
	print("解锁新范围")


func _on_optionleft_released() -> void:
	$"Board/Sprite2D/右解锁".modulate = Color.WHITE
	$"Board/Sprite2D/左解锁".modulate = Color.YELLOW*1.2
	rightpoint =0 
	leftpoint += 1 
	if leftpoint > 1:
		if couldshop:
			couldshop = 0
			_acceptdirs(tounlockdirs_1)
			$"Board/Sprite2D/右解锁".modulate = Color.WHITE*0.5
			$"Board/Sprite2D/左解锁".modulate = Color.WHITE*0.5
			$Board/Sprite2D/Optionleft.modulate = Color.WHITE*0.1
			$Board/Sprite2D/Optionright.modulate = Color.WHITE*0.5


func _on_optionright_released() -> void:
	$"Board/Sprite2D/右解锁".modulate = Color.YELLOW*1.2
	$"Board/Sprite2D/左解锁".modulate = Color.WHITE
	leftpoint = 0 
	rightpoint +=1 
	if rightpoint > 1:
		if couldshop:
			couldshop = 0
			_acceptdirs(tounlockdirs_2)
			$"Board/Sprite2D/右解锁".modulate = Color.WHITE*0.5
			$"Board/Sprite2D/左解锁".modulate = Color.WHITE*0.5
			$Board/Sprite2D/Optionleft.modulate = Color.WHITE*0.5
			$Board/Sprite2D/Optionright.modulate = Color.WHITE*0.1


func _on_exitbutton_released() -> void:
	leftpoint = 0
	rightpoint =0 
	if not couldshop:
		_hideandshow()
