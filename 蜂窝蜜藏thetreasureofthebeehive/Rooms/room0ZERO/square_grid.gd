class_name Grid
extends Node2D
@export var hardness : float = 0.1
@export var nummode : int = 2
##1为经典。2为曼哈顿。3为切比雪夫
@export var width : int = 10
@export var highth : int = 9
@onready var cells_container: Node2D = $Cells

@onready var square_fire_putter: Node2D = $SquareFi
var cells :Array[Cell]

var cell = preload("res://Rooms/room0ZERO/square_cell.tscn")

func _ready() -> void:
	visible = 1
	_test()
	
	
func _addgridnew():
	var spawnwidth = width
	var spawnhighth = highth
	var highspawned = 0
	cells_container.position = Vector2(-8*width,-8*highth,)
	while highspawned < spawnhighth:
		var widespawned = 0
		highspawned +=1
		while widespawned < spawnwidth:
			widespawned += 1
			var cell0 :Cell= cell.instantiate()
			cells_container.add_child(cell0)
			cell0.gridpos = Vector2(widespawned,highspawned)
			cell0.position = Vector2(16*(widespawned-1)+8,16*(highspawned-1)+8)
			cell0.nummode = nummode
			cells.append(cell0)
			await get_tree().process_frame
func _startspawn():
	for i in cells:
		i.queue_free()
		await get_tree().process_frame
	# 清空 cells 数组，避免引用已释放的对象
	cells.clear()
	# 使用时间作为随机数种子，确保每次生成的雷位置都不同
	randomize()
	_addgridnew()
	var pointwait :int = 0 
	var pointtowait :int = roundi(width*highth*1.4)
	while pointwait < pointtowait:
		pointwait += 1
		await get_tree().process_frame
	var needfirenum:int=0
	var needfirepos =[]
	if nummode == 1:
		needfirenum =max(roundi( hardness* width*highth/40),1)
		needfirepos= _generate_classic_no_guess_mines(width,highth,needfirenum)
	elif nummode == 2:
		needfirenum = max(roundi((log(hardness)+0.5)*width*highth/50),1)
		needfirepos= _generate_manhattan_no_guess_mines(width,highth,needfirenum)
	elif nummode == 3:
		needfirenum =max(roundi( hardness* width*highth/60),1)
		needfirepos= _generate_classic_no_guess_mines(width,highth,needfirenum)
	else:
		needfirenum =max(roundi( hardness* width*highth/45),1)
		needfirepos= _generate_classic_no_guess_mines(width,highth,needfirenum)
	print("本局雷数",str(needfirenum))
	# 确保生成的雷数不超过设定值
	if needfirepos.size() > needfirenum:
		needfirepos = needfirepos.slice(0, needfirenum)
		print("雷数过多，已削减到", str(needfirenum))
	# 确保生成的雷数不少于设定值（如果可能）
	elif needfirepos.size() < needfirenum:
		print("警告：生成的雷数少于设定值，当前雷数：", needfirepos.size(), "，设定雷数：", needfirenum)
		# 更新实际雷数
		needfirenum = needfirepos.size()
	$"../..".firedleft = needfirenum
	for a in needfirepos:
		for b in cells:
			if a == b.gridpos:
				b.fired = true
				print("雷坐标",a)
	GlobalSignal.roomspawned.emit()
	pass
# 单个函数：生成无猜扫雷的雷区位置数组
# 参数：
#   x: 网格宽度（列数）
#   y: 网格高度（行数）
#   firednum: 雷的总数
# 返回：Array[Vector2] 存储所有雷的位置（Vector2(x, y)，对应列、行）
func _generate_classic_no_guess_mines(x: int, y: int, firednum: int):
	var firedcells: Array[Vector2] = []
	# 安全校验：雷数不能超过网格总数（留至少1个安全起点）
	
	var total_cells = x * y
	# 确保至少预留1个安全起点，对于小网格使用更小的安全区
	var safe_zone_size = min(9, total_cells - 1)
	var max_safe_mines = max(0, total_cells - safe_zone_size)
	var actual_mine_num = min(firednum, max_safe_mines)
	# 确保至少生成1个雷，即使网格很小
	if actual_mine_num <= 0 and total_cells > 1:
		actual_mine_num = 1
		print("警告：网格太小，强制生成1个雷")
	elif actual_mine_num <= 0:
		print("警告：网格太小或雷数设置错误，无法生成雷区")
		return []
	
	# 2. 配置重试规则：最多10次，失败则用第10次结果
	var max_retry = 10
	var retry_count = 0
	var last_generated_mines: Array[Vector2] = []  # 存储最后一次生成的雷区
	
	# 3. 循环生成雷区
	while retry_count < max_retry:
		retry_count += 1
		# 随机选安全区起点，确保在小网格上也能正常工作
		var start_col = 0
		var start_row = 0
		if x >= 3 and y >= 3:
			start_col = randi() % (x - 2) + 1
			start_row = randi() % (y - 2) + 1
		else:
			# 对于小网格，使用中心位置或第一个格子作为安全区起点
			start_col = x / 2
			start_row = y / 2
		var safe_zone: Array[Vector2] = []
		for r in range(start_row - 1, start_row + 2):
			for c in range(start_col - 1, start_col + 2):
				safe_zone.append(Vector2(c, r))
		
		# 随机布雷（排除安全区）
		var all_cells: Array[Vector2] = []
		for r in range(y):
			for c in range(x):
				var cell = Vector2(c, r)
				if cell not in safe_zone:
					all_cells.append(cell)
		all_cells.shuffle()
		firedcells = all_cells.slice(0, actual_mine_num)
		# 记录当前生成的雷区（作为本次重试的候选）
		last_generated_mines = firedcells.duplicate()
		
		# ------------------- 可解性验证逻辑 -------------------
		var known_safe: Array[Vector2] = []
		var known_mines: Array[Vector2] = firedcells.duplicate()
		var unknown_cells: Array[Vector2] = []
		
		# 洪水填充展开起点0区
		var queue: Array[Vector2] = [Vector2(start_col, start_row)]
		var visited: Array[Vector2] = [Vector2(start_col, start_row)]
		while queue.size() > 0:
			var current = queue.pop_front()
			var c = current.x
			var r = current.y
			var adj_mine_count = 0
			for dr in [-1, 0, 1]:
				for dc in [-1, 0, 1]:
					if dr == 0 and dc == 0:
						continue
					var nc = c + dc
					var nr = r + dr
					if nc >= 0 and nc < x and nr >= 0 and nr < y and Vector2(nc, nr) in firedcells:
						adj_mine_count += 1
			if adj_mine_count == 0:
				for dr in [-1, 0, 1]:
					for dc in [-1, 0, 1]:
						if dr == 0 and dc == 0:
							continue
						var nc = c + dc
						var nr = r + dr
						var n_cell = Vector2(nc, nr)
						if nc >= 0 and nc < x and nr >= 0 and nr < y and n_cell not in visited and n_cell not in firedcells:
							visited.append(n_cell)
							queue.append(n_cell)
		known_safe = visited.duplicate()
		
		# 初始化未知格
		for r in range(y):
			for c in range(x):
				var cell = Vector2(c, r)
				if cell not in known_safe and cell not in known_mines:
					unknown_cells.append(cell)
		
		# 约束传播验证
		var has_new_info = true
		while has_new_info:
			has_new_info = false
			var new_safe: Array[Vector2] = []
			var new_mines: Array[Vector2] = []
			
			for safe_cell in known_safe:
				var c = safe_cell.x
				var r = safe_cell.y
				var hint_num = 0
				for dr in [-1, 0, 1]:
					for dc in [-1, 0, 1]:
						if dr == 0 and dc == 0:
							continue
						var nc = c + dc
						var nr = r + dr
						if nc >= 0 and nc < x and nr >= 0 and nr < y and Vector2(nc, nr) in firedcells:
							hint_num += 1
				if hint_num == 0:
					continue
				
				var adj_mine = 0
				var adj_safe = 0
				var adj_unknown: Array[Vector2] = []
				for dr in [-1, 0, 1]:
					for dc in [-1, 0, 1]:
						if dr == 0 and dc == 0:
							continue
						var nc = c + dc
						var nr = r + dr
						var n_cell = Vector2(nc, nr)
						if nc >= 0 and nc < x and nr >= 0 and nr < y:
							if n_cell in known_mines:
								adj_mine += 1
							elif n_cell in known_safe:
								adj_safe += 1
							else:
								adj_unknown.append(n_cell)
				
				if adj_mine == hint_num and adj_unknown.size() > 0:
					for cell in adj_unknown:
						if cell not in new_safe:
							new_safe.append(cell)
					has_new_info = true
				elif (hint_num - adj_mine) == adj_unknown.size() and adj_unknown.size() > 0:
					for cell in adj_unknown:
						if cell not in new_mines:
							new_mines.append(cell)
					has_new_info = true
			
			# 更新已知状态
			for cell in new_safe:
				if cell not in known_safe:
					known_safe.append(cell)
					if cell in unknown_cells:
						unknown_cells.erase(cell)
			for cell in new_mines:
				if cell not in known_mines:
					known_mines.append(cell)
					if cell in unknown_cells:
						unknown_cells.erase(cell)
		
		# 验证通过：直接返回当前无猜雷区
		if unknown_cells.size() == 0:
			print("第", retry_count, "次重试生成无猜雷区成功")
			return firedcells
	
	# 重试10次均失败：返回最后一次生成的雷区（放弃无猜要求）
	print("警告：重试", max_retry, "次仍无法生成无猜雷区，使用第", max_retry, "次生成的结果")
	return last_generated_mines

func _generate_manhattan_no_guess_mines(x: int, y: int, firednum: int, min_mine_distance: int = 7):
# 距离型无猜扫雷：生成雷区（核心是控制雷的最小曼哈顿距离）
# 参数：
#   x: 网格宽度  y: 网格高度  firednum: 雷数
#   min_mine_distance: 雷之间的最小曼哈顿距离（推荐≥7）
	# 安全校验：雷数不能超过网格总数（留至少1个安全起点）
	var total_cells = x * y
	# 确保至少预留1个安全起点，对于小网格使用更小的安全区
	var safe_zone_size = min(9, total_cells - 1)
	var max_safe_mines = max(0, total_cells - safe_zone_size)
	var actual_mine_num = min(firednum, max_safe_mines)
	# 确保至少生成1个雷，即使网格很小
	if actual_mine_num <= 0 and total_cells > 1:
		actual_mine_num = 1
		print("警告：网格太小，强制生成1个雷")
	elif actual_mine_num <= 0:
		print("警告：网格太小或雷数设置错误，无法生成曼哈顿雷区")
		return []
	
	# 配置重试规则：最多10次，失败则用第10次结果
	var max_retry = 10
	var retry_count = 0
	var last_generated_mines: Array[Vector2] = []  # 存储最后一次生成的雷区
	
	# 循环生成雷区
	while retry_count < max_retry:
		retry_count += 1
		# 随机选安全区起点，确保在小网格上也能正常工作
		var start_col = 0
		var start_row = 0
		if x >= 3 and y >= 3:
			start_col = randi() % (x - 2) + 1
			start_row = randi() % (y - 2) + 1
		else:
			# 对于小网格，使用中心位置或第一个格子作为安全区起点
			start_col = x / 2
			start_row = y / 2
		var safe_zone: Array[Vector2] = []
		for r in range(start_row - 1, start_row + 2):
			for c in range(start_col - 1, start_col + 2):
				safe_zone.append(Vector2(c, r))
		
		# 逐颗布雷，保证最小曼哈顿距离
		var mines: Array[Vector2] = []
		var max_retry_per_mine = 100  # 单颗雷的最大重试次数
		var retry_count_per_mine = 0
		while mines.size() < actual_mine_num and retry_count_per_mine < max_retry_per_mine * actual_mine_num:
			# 随机生成候选雷位（排除安全区）
			var candidate_col = randi() % x
			var candidate_row = randi() % y
			var candidate = Vector2(candidate_col, candidate_row)
			
			# 检查是否在安全区
			if candidate in safe_zone:
				retry_count_per_mine += 1
				continue
			
			# 检查与已布雷的最小曼哈顿距离
			var is_valid = true
			for mine in mines:
				var manhattan_dist = abs(candidate.x - mine.x) + abs(candidate.y - mine.y)
				if manhattan_dist < min_mine_distance:
					is_valid = false
					break
			
			# 符合距离要求则加入雷区
			if is_valid:
				mines.append(candidate)
			else:
				retry_count_per_mine += 1
		
		# 若雷数不足，补充剩余雷（放弃距离要求）
		if mines.size() < actual_mine_num:
			var all_cells: Array[Vector2] = []
			for r in range(y):
				for c in range(x):
					var cell = Vector2(c, r)
					if cell not in mines and cell not in safe_zone:
						all_cells.append(cell)
			all_cells.shuffle()
			var need_add = actual_mine_num - mines.size()
			mines += all_cells.slice(0, need_add)
		
		# 记录当前生成的雷区
		last_generated_mines = mines.duplicate()
		
		# ------------------- 可解性验证逻辑 -------------------
		var known_safe: Array[Vector2] = []
		var known_mines: Array[Vector2] = mines.duplicate()
		var unknown_cells: Array[Vector2] = []
		
		# 洪水填充展开起点0区
		var queue: Array[Vector2] = [Vector2(start_col, start_row)]
		var visited: Array[Vector2] = [Vector2(start_col, start_row)]
		while queue.size() > 0:
			var current = queue.pop_front()
			var c = current.x
			var r = current.y
			var adj_mine_count = 0
			for dr in [-1, 0, 1]:
				for dc in [-1, 0, 1]:
					if dr == 0 and dc == 0:
						continue
					var nc = c + dc
					var nr = r + dr
					if nc >= 0 and nc < x and nr >= 0 and nr < y and Vector2(nc, nr) in mines:
						adj_mine_count += 1
			if adj_mine_count == 0:
				for dr in [-1, 0, 1]:
					for dc in [-1, 0, 1]:
						if dr == 0 and dc == 0:
							continue
						var nc = c + dc
						var nr = r + dr
						var n_cell = Vector2(nc, nr)
						if nc >= 0 and nc < x and nr >= 0 and nr < y and n_cell not in visited and n_cell not in mines:
							visited.append(n_cell)
							queue.append(n_cell)
		known_safe = visited.duplicate()
		
		# 初始化未知格
		for r in range(y):
			for c in range(x):
				var cell = Vector2(c, r)
				if cell not in known_safe and cell not in known_mines:
					unknown_cells.append(cell)
		
		# 约束传播验证
		var has_new_info = true
		while has_new_info:
			has_new_info = false
			var new_safe: Array[Vector2] = []
			var new_mines: Array[Vector2] = []
			
			for safe_cell in known_safe:
				var c = safe_cell.x
				var r = safe_cell.y
				var hint_num = 0
				for dr in [-1, 0, 1]:
					for dc in [-1, 0, 1]:
						if dr == 0 and dc == 0:
							continue
						var nc = c + dc
						var nr = r + dr
						if nc >= 0 and nc < x and nr >= 0 and nr < y and Vector2(nc, nr) in mines:
							hint_num += 1
				if hint_num == 0:
					continue
				
				var adj_mine = 0
				var adj_safe = 0
				var adj_unknown: Array[Vector2] = []
				for dr in [-1, 0, 1]:
					for dc in [-1, 0, 1]:
						if dr == 0 and dc == 0:
							continue
						var nc = c + dc
						var nr = r + dr
						var n_cell = Vector2(nc, nr)
						if nc >= 0 and nc < x and nr >= 0 and nr < y:
							if n_cell in known_mines:
								adj_mine += 1
							elif n_cell in known_safe:
								adj_safe += 1
							else:
								adj_unknown.append(n_cell)
				
				if adj_mine == hint_num and adj_unknown.size() > 0:
					for cell in adj_unknown:
						if cell not in new_safe:
							new_safe.append(cell)
					has_new_info = true
				elif (hint_num - adj_mine) == adj_unknown.size() and adj_unknown.size() > 0:
					for cell in adj_unknown:
						if cell not in new_mines:
							new_mines.append(cell)
					has_new_info = true
			
			# 更新已知状态
			for cell in new_safe:
				if cell not in known_safe:
					known_safe.append(cell)
					if cell in unknown_cells:
						unknown_cells.erase(cell)
			for cell in new_mines:
				if cell not in known_mines:
					known_mines.append(cell)
					if cell in unknown_cells:
						unknown_cells.erase(cell)
		
		# 验证通过：直接返回当前无猜雷区
		if unknown_cells.size() == 0:
			print("第", retry_count, "次重试生成曼哈顿无猜雷区成功")
			return mines
	
	# 重试10次均失败：返回最后一次生成的雷区（放弃无猜要求）
	print("警告：重试", max_retry, "次仍无法生成曼哈顿无猜雷区，使用第", max_retry, "次生成的结果")
	return last_generated_mines


# 辅助函数：计算指定格子到最近雷的曼哈顿距离
func get_manhattan_distance_to_nearest_mine(cell: Vector2, mines: Array[Vector2]):
	if cell in mines:
		return -1  # 雷格标记为-1
	var min_dist = 999  # 初始值设为极大
	for mine in mines:
		var dist = abs(cell.x - mine.x) + abs(cell.y - mine.y)
		if dist < min_dist:
			min_dist = dist
	return min_dist

# 测试示例


func _test():
	# 生成9x9网格、10个雷的无猜雷区
	var mine_positions = _generate_classic_no_guess_mines(9, 9, 10)
	print("生成的雷位置test_classic：", mine_positions)
	mine_positions = _generate_manhattan_no_guess_mines(9, 9, 10)
	print("生成的雷位置test_manhattan：", mine_positions)
