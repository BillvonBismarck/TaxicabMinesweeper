extends Resource
class_name AssistantDiagroup
@export var Pics:AssistantPic
@export var NumDias:Array[AssistantDia]
##不同模式下开出不同数字概率触发
##0~9common,##10~19Manhattan
@export var FireDias:Array[AssistantDia]
##flag和fire
##0openfire，2+flagged，1falggedfire
@export var RoomDias:Array[AssistantDia]
##0~5roomspawn时，6~8common局胜利，9~11Manhattan局胜利
