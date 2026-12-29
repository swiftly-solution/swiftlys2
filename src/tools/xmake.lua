target("tools")
    set_kind("shared")
    add_rules("utils.symbols.export_all")
    add_includedirs("src/tools", { public = true })
    add_includedirs("..")
    set_runtimes("MT")
    add_files("*.cpp", { cxxflags = "-rdynamic -g1" })

    -- std::string crosses the module boundary, so the ABI must match s2sdk's
    if not is_plat("windows") then
        add_defines("_GLIBCXX_USE_CXX11_ABI=0")
    end
