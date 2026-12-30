extends Node2D
class_name DirectionsDisplayer

var directionsdefault :Array[Vector2]


func _display(dirs:Array[Vector2]):
	for u in get_children():
		for v in u.get_children():
			v.modulate = Color.WHITE
	for i in dirs:
		if abs(i.x) <= 3 and abs(i.y) <= 3 :
			var nodepath :String = str(roundi(i.y))+"/"+str(roundi(i.x))
			var node0:Sprite2D = self.get_node(nodepath)
			node0.modulate *=4
