extends SceneTree

# Existing .import files already point to the exported, runtime-ready resources.
# Running the editor's importer on these incomplete source assets would lose them.
var packer := PCKPacker.new()
var game_root: String
var script_stub: String
var counts := {"scripts": 0, "imports": 0}

func add(path: String, source: String) -> bool:
    var error := packer.add_file("res://" + path, source)
    if error != OK:
        printerr("Unable to pack ", path, ": ", error_string(error))
    return error == OK

func tree(rel: String) -> bool:
    var dir := DirAccess.open(game_root.path_join(rel))
    if dir == null:
        printerr("Missing resource directory: ", rel)
        return false
    dir.include_hidden = true
    for name in dir.get_files():
        var dest := rel.path_join(name)
        var source := game_root.path_join(dest)
        if rel.begins_with("src"):
            if not name.ends_with(".cs") or not FileAccess.get_file_as_string(source).contains("[ScriptPath("):
                continue
            # The actual script implementations live in the compiled AOT library.
            source = script_stub
            counts.scripts += 1
        if name.ends_with(".import"):
            counts.imports += 1
        if not add(dest, source):
            return false
    for subdir in dir.get_directories():
        if not tree(rel.path_join(subdir)):
            return false
    return true

func _initialize() -> void:
    var args := OS.get_cmdline_user_args()
    if args.size() != 2:
        printerr("Expected absolute project directory and output PCK.")
        quit(1)
        return
    game_root = args[0]
    script_stub = args[1] + ".stub"
    var stub := FileAccess.open(script_stub, FileAccess.WRITE)
    stub.store_8(10)
    stub.close()
    if packer.pck_start(args[1]) != OK:
        quit(1)
        return
    for file in ["project.godot", ".godot/uid_cache.bin", ".godot/global_script_class_cache.cfg", "Godot-LICENSE.txt"]:
        if not add(file, game_root.path_join(file)):
            quit(1)
            return
    for folder in ["assets", "scenes", "src", ".godot/imported", ".godot/exported"]:
        if not tree(folder):
            quit(1)
            return
    if packer.flush() != OK or not ProjectSettings.load_resource_pack(args[1]):
        quit(1)
        return
    DirAccess.remove_absolute(script_stub)
    print("Packed ", counts.scripts, " C# script paths and ", counts.imports, " imported assets.")
    for required in ["src/Core/Boot.cs", "scenes/Boot.tscn.remap", ".godot/uid_cache.bin", "assets/app/sosy_xp_wallpaper.png"]:
        if not FileAccess.file_exists("res://" + required):
            printerr("Missing PCK path: ", required)
            quit(1)
            return
    quit(0 if counts.scripts >= 66 and counts.imports >= 817 else 1)
