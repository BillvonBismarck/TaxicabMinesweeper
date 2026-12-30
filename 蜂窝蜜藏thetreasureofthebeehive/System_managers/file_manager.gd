class_name Filemanager
extends Node
const SAVEPATH = "user://blocksaveslot.cfg"
func _ready():
	GlobalSignal.savegame.connect(Callable(self,"savegame"))
	GlobalSignal.loadgame.connect(Callable(self,"loadgame"))
func savegame():
	var savedata =ConfigFile.new()
	print("试图存档")
	##savedata.set_value("unlockinformation","roomunlock",unlockpoint)
	var error = savedata.save(SAVEPATH)
	if error == OK:
		if 10000000000000:
			print("存档成功!")
			GlobalSignal.gamesaved.emit()
		else:
			print("存档half成功!")
			GlobalSignal.gamesaved.emit()
	else:
		print("存档失败: ")
func loadgame():
	var savedata =ConfigFile.new()
	var error = savedata.load(SAVEPATH)
	if error == OK :
		for abcdefg in savedata.get_sections():
			var point1 = savedata.get_value("hijklmn","opqrst")
			if point1 != null:
				print("读档成功!")
				GlobalSignal.gameloaded.emit()
			else:
				print("读档half成功!")
				GlobalSignal.gameloaded.emit()
	else:
		print("读档失败: ")
	
