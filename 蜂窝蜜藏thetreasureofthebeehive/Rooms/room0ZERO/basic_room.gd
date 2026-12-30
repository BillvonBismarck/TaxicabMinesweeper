extends Node2D


@onready var square_grid: Grid = $Board/SquareGrid
@onready var shop_window: CellSkillShop = $Shop_window

var roundnum :int = 0
var hardness :float = 0.0
var nummode:int = 0

var firedleft:int =0
var flaggedfirednow :int =0
var flagongrid :int =0


func _ready() -> void:
	GlobalSignal.flagged.connect(Callable(self,"_refreshflag"))
	GlobalSignal.flagged.connect(Callable(self,"_refreshflaggedfire"))
	##
	$Texts/Timeleft.visible = 1
	$Texts/ModeName.visible = 1
	$Texts/HardNum.visible = 1
	$Texts/Score.visible = 1
	$Texts/Fireleft.visible = 1
	$Texts/Dialogboard.visible = 1
	##
	_roomrestart()

func _roomrestart():
	firedleft = 0
	flaggedfirednow =0
	flagongrid =0
	var point0:int = roundi(roundnum/2)
	var point1:int = roundnum%2
	if point1 == 1 and roundnum > 10:
		nummode = 2
	else:
		nummode = 1
	hardness += 0.1/max((point0**0.5),1)
	square_grid.hardness = hardness
	square_grid.nummode = nummode
	square_grid._startspawn()



func _refreshflaggedfire(id):
	if not id:
		flaggedfirednow -= 1
	else :
		flaggedfirednow += 1
	_checkwin()
func _refreshflag(id):
	if not id :
		flagongrid -= 1
	else :
		flagongrid += 1
	_checkwin()


func _checkwin():
	print("checkwin")
	if firedleft == flaggedfirednow and firedleft == flagongrid:
		print("win")
		GlobalSignal.gamewin.emit()
		shop_window._hideandshow()
		await get_tree().create_timer(2,1,0,1).timeout
		await GlobalSignal.shophide
		_roomrestart()
		
	
