extends Resource
class_name AssistantDia
enum Picwith {
	COMMON,
	HAPPY,
	SAD,
	CONFUSED,
	RELEVANT
}
@export var pic :Picwith
@export_multiline var words:String
