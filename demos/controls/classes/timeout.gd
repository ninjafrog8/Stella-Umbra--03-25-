extends RefCounted
class_name TimeoutProperty

var TIMEOUT_TIME : float
var is_active : bool = false
var data : Variant
var ANY_NODE : Node
var elapsed := -1.0

var highest_id = 0.0

func _init(timeout : float, any_node : Node):
    TIMEOUT_TIME = timeout
    ANY_NODE = any_node
    
    deactivate()
    
func activate(data_ = null):
    elapsed = 0.0
    is_active = true
    data = data_
    await _await_deactive()
    
func _await_deactive():
    var id = highest_id + 1
    highest_id = id
    
    while elapsed < TIMEOUT_TIME and is_active:
        if id < highest_id:
            return
            
        elapsed += ANY_NODE.get_process_delta_time()
        if is_instance_valid(ANY_NODE):
            await ANY_NODE.get_tree().process_frame
        ## prevent parallel
        
    deactivate()
    
func deactivate():
    elapsed = -1.0
    is_active = false
    data = null
		
class CoyoteTimeTimeout extends TimeoutProperty:
    enum Surface { NONE, FLOOR, WALL }
        
    func deactivate():
        super()
        data = Surface.NONE
        
    func was_wall():
        return is_active and data == Surface.WALL	
            
    func was_floor():
        return is_active and data == Surface.FLOOR
        