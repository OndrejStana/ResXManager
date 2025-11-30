## ResXTool Manager

This is a tool to Sort & Populate missing resource.

Usage - `ResXTool <action> -options`

### Actions

`Help (-?)`
* Shows help.

`Fill <Source> <Target> [<Sort>] [<CopyComments>] ` 
* Populates missing resources from the source resource file into the target resource file.

```
    Option              Description
    Source* (-S)        The name of the source .resx file.
    Target* (-T)        The name of the target .resx file.
    Sort (-So)          Flag to determine whether to sort the target .resx file. [Default='True'] 
    CopyComments (-C)   Flag to determine whether to copy comments from the source to the target .resx file. [Default='False'] 
```

`Sort <FileName>`
* Sorts the contents of the .resx file.

```
    Option           Description                                                                                                                                                                                                        
    FileName* (-F)   The filename of .resx file to sort.                                                                                                                                                                                
```

