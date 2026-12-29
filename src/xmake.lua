--- @type string[]
local modules = {
    "environment",
    "filesystem",
    "tools",
}

for i = 1, #modules do
    includes(modules[i])

    target("swiftlys2")
        add_deps(modules[i])
        remove_files(modules[i] .. "/**.cpp")
    target_end()
end
