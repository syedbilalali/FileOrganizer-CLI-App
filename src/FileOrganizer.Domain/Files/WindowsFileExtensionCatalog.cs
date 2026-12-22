namespace FileOrganizer.Domain.Files;

/// <summary>
/// Classifies a curated set of common Windows and cross-platform file extensions.
/// Unknown extensions are preserved and classified as <see cref="FileCategory.Other"/>.
/// Classification uses only file names and never reads file contents.
/// </summary>
public static class WindowsFileExtensionCatalog
{
    private static readonly Dictionary<string, FileCategory> ExtensionCategories = CreateExtensionCategories();
    private static readonly Dictionary<string, FileCategory> CompoundExtensionCategories = CreateCompoundExtensionCategories();

    /// <summary>
    /// Classifies a file name, preferring known compound suffixes before its final extension.
    /// A single leading-dot name such as <c>.gitignore</c> is treated as extensionless.
    /// </summary>
    public static FileTypeClassification ClassifyFileName(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string trimmedName = fileName.TrimEnd('\\', '/');
        int separatorIndex = trimmedName.LastIndexOfAny(['\\', '/']);
        string name = trimmedName[(separatorIndex + 1)..];
        if (name.Length == 0)
        {
            return new FileTypeClassification(string.Empty, FileCategory.Other);
        }

        string extension;
        if (name[0] == '.' && name.IndexOf('.', 1) < 0)
        {
            extension = string.Empty;
        }
        else
        {
            string? compoundExtension = CompoundExtensionCategories.Keys
                .Where(candidate => name.Length > candidate.Length &&
                    name.EndsWith(candidate, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(candidate => candidate.Length)
                .FirstOrDefault();

            if (compoundExtension is not null)
            {
                extension = compoundExtension;
            }
            else
            {
                int lastDot = name.LastIndexOf('.');
                extension = lastDot <= 0 || lastDot == name.Length - 1
                    ? string.Empty
                    : name[lastDot..];
            }
        }

        return ClassifyExtension(extension);
    }

    /// <summary>
    /// Classifies an extension value, accepting either <c>pdf</c> or <c>.pdf</c> case-insensitively.
    /// Unknown values are returned normalized with the Other category.
    /// </summary>
    public static FileTypeClassification ClassifyExtension(string? extension)
    {
        string normalizedExtension = NormalizeExtension(extension);
        if (CompoundExtensionCategories.TryGetValue(normalizedExtension, out FileCategory compoundCategory))
        {
            return new FileTypeClassification(normalizedExtension, compoundCategory);
        }

        if (ExtensionCategories.TryGetValue(normalizedExtension, out FileCategory category))
        {
            return new FileTypeClassification(normalizedExtension, category);
        }

        return new FileTypeClassification(normalizedExtension, FileCategory.Other);
    }

    private static string NormalizeExtension(string? extension)
    {
        string normalized = extension?.Trim().ToLowerInvariant() ?? string.Empty;
        if (normalized.Length == 0)
        {
            return string.Empty;
        }

        return normalized[0] == '.' ? normalized : $".{normalized}";
    }

    private static Dictionary<string, FileCategory> CreateExtensionCategories()
    {
        var categories = new Dictionary<string, FileCategory>(StringComparer.OrdinalIgnoreCase);

        Add(categories, FileCategory.DocumentsAndEbooks,
            "pdf doc docx docm dot dotx dotm xls xlsx xlsm xlsb xlt xltx xltm xlam ppt pptx pptm pps ppsx ppsm pot potx potm " +
            "odt ott ods ots odp otp odg odf odc odi odm fodt fods fodp rtf txt text md markdown rst tex latex wpd wps pub " +
            "one onetoc2 vsd vsdx vss vssx vst vstx xps oxps epub mobi azw azw3 azw4 kfx djvu djv chm pages numbers key " +
            "abw lwp cwk sdw sdc sdd sxw sxc sxi sxm lit lrf prc fb2 cbr cbz cb7 cbt cba"
        );
        Add(categories, FileCategory.Images,
            "bmp dib gif heic heif ico cur jpeg jpg jpe jfif jif jfi png apng tif tiff webp avif avifs jxl pcx tga targa " +
            "dds exr hdr jp2 j2k jpf jpx jpm cr2 cr3 nef nrw arw dng raf rw2 orf pef srw 3fr ari bay cap dcs dcr drf eip " +
            "erf fff gpr iiq kdc mdc mos rwl x3f pnm pbm pgm ppm pam qoi svg svgz emf wmf pntg icns"
        );
        Add(categories, FileCategory.Audio,
            "aac ac3 aiff aif aifc alac amr ape au caf dff dsf flac m4a m4b m4p mid midi mka mp3 mpa mpc oga ogg opus " +
            "ra ram riff spx voc wav wave wma weba aacp adts cda dss dvf gsm iklax mmf msf nmf ofr ofs psf sd2 tta vox wv 8svx"
        );
        Add(categories, FileCategory.Video,
            "3g2 3gp 3gpp asf avi bik dav dvr-ms f4v f4p f4a f4b flv m1v m2v m2ts m2t m4v mkv mov movie mp2v mp4 mpe " +
            "mpeg mpg mpv mxf nsv nut ogv ogm rm rmvb roq svi vob webm wmv yuv amv divx dv ivf mjpeg mjpg mk3d " +
            "mts tod trp viv wtv xvid mod m2p"
        );
        Add(categories, FileCategory.ArchivesAndBundles,
            "7z ace alz arc arj bh bz bz2 cab cfs cpio gca gz ha hki ice jar lha lzh lz lz4 lzma lzo lzx pak part01 " +
            "rar r00 r01 r02 r03 r04 r05 r06 r07 r08 r09 sda sea sen sit sitx sqx tar tgz tbz tbz2 txz tlz taz tz tzo " +
            "xz z zst zip zipx zoo zpaq vsix nupkg snupkg whl egg gem war ear ipa xar"
        );
        Add(categories, FileCategory.ExecutablesAndInstallers,
            "exe com msi msp mst msu msix appx appxbundle msixbundle appinstaller appref-ms clickonce setup install pkg " +
            "rpm run appimage flatpak snap deb aab apk"
        );
        Add(categories, FileCategory.ScriptsAndSourceCode,
            "asm s h i ii cc cp cpp cxx hh hpp hxx inl ipp tcc cs csx fs fsx fsi vb vbs vbe bas cls frm java class kt kts " +
            "scala sc groovy gvy gy gsh go rs swift m mm py pyw pyi pyd pyo ipynb rb rake gemspec php phtml phar pl pm t " +
            "pm6 lua dart ex exs erl hrl clj cljs cljc edn hs lhs ml mli mll mly ocaml nim nims zig v vala vo hdl sv " +
            "vhdl verilog svh vh tcl tk awk sed sh bash zsh fish ps1 psm1 psd1 bat cmd js mjs cjs jsx ts tsx cts " +
            "sqlproj csproj fsproj vbproj sln slnx proj props targets xaml resx razor cshtml vbhtml gitattributes gitignore " +
            "editorconfig dockerfile makefile cmake gradle pom sbt bzl"
        );
        Add(categories, FileCategory.DataAndStructuredText,
            "csv tsv tab psv ssv dat json jsonc jsonl ndjson geojson topojson xml xsd xsl xslt dtd rng rnc yaml yml toml " +
            "ini cfg conf config properties env dotenv log out sql sqlite sqlite3 db db3 mdb accdb ldb sdbf parquet avro " +
            "orc feather arrow h5 hdf hdf5 netcdf nc grib grb dta sav sas7bdat por xpt mat pkl pickle pklz msgpack bson " +
            "cbor protobuf proto thrift capnp fbs notebook lock sum checksum sha1 sha256 sha512 md5 rdf ttl nt n3 nq trig " +
            "sparql owl xmp plist"
        );
        Add(categories, FileCategory.Web,
            "htm html xhtml shtml mhtml mht css scss sass less styl stylus jsp asp aspx ascx ashx asmx twig jinja j2 njk " +
            "hbs handlebars mustache ejs pug jade vue svelte astro mdx webmanifest map"
        );
        Add(categories, FileCategory.EmailAndCalendar,
            "eml msg mbox emlx pst ost nsf tnef winmail ics ical vcs vcf vcard cal calendar olk"
        );
        Add(categories, FileCategory.Fonts,
            "ttf otf woff woff2 eot fon fnt pfa pfb pfm afm amfm acfm bdf suit dfont gdr sfd ufo vfb vfc"
        );
        Add(categories, FileCategory.DesignCadAnd3D,
            "ai indd idml qxd qxp psd psb sketch fig afdesign afphoto afpub kra ora xcf procreate ase aseprite clip sai sai2 " +
            "blend blend1 c4d 3ds 3mf 3dm dae dwg dxf fbx glb gltf max ma mb obj stl step stp iges igs skp sldprt sldasm " +
            "slddrw prt catpart catproduct catdrawing ipt iam idw rvt rfa ifc gcode cam eps aep aepx prproj mogrt drp " +
            "fcpxml fcpbundle cdr cpt indb idap icad pcb sch brd gbr gerber vrtp blendcache"
        );
        Add(categories, FileCategory.DiskImagesAndVirtualMachines,
            "iso img vhd vhdx vhdset avhd avhdx vmdk vdi qcow qcow2 vfd wim esd swm udf dmg sparseimage sparsebundle " +
            "ova ovf vbox vbox-prev vbox-extpack vmx vmsd vmsn vmss vmxf nvram vmem vmsw pvm xva"
        );
        Add(categories, FileCategory.BackupAndSynchronization,
            "bak backup bkp bkf old orig tmp temp swp swn autosave wbcat wbverify qbb qbw tib v2i iv2i sv2i mrimg mrbak " +
            "gho ghs pbd acronis tdb sync syncthing rclone cryptomator vault borg restic duplicity"
        );
        Add(categories, FileCategory.WindowsSystemAndConfiguration,
            "sys dll ocx drv cpl ax mui inf inx cat pol adm admx adml reg regtrans-ms blf evtx evt etl dmp wer manifest " +
            "application appconfig msstyles nls tlb typelib msc wsf wsh wsc"
        );
        Add(categories, FileCategory.ShortcutsAndLinks,
            "lnk url website webloc alias shortcut desktop"
        );

        return categories;
    }

    private static Dictionary<string, FileCategory> CreateCompoundExtensionCategories()
    {
        var categories = new Dictionary<string, FileCategory>(StringComparer.OrdinalIgnoreCase);
        Add(categories, FileCategory.ArchivesAndBundles, "tar.gz tar.bz2 tar.xz tar.zst tar.lz tar.lz4 tar.br tar.7z");
        Add(categories, FileCategory.BackupAndSynchronization, "bak.gz sql.gz");
        return categories;
    }

    private static void Add(Dictionary<string, FileCategory> categories, FileCategory category, string extensions)
    {
        foreach (string value in extensions.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string extension = NormalizeExtension(value);
            if (!categories.TryAdd(extension, category))
            {
                throw new InvalidOperationException($"File extension '{extension}' is mapped more than once.");
            }
        }
    }
}
