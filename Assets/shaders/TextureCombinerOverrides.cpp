// File Format v1.0

// These enums and structs are verbatim copies of code within the Unity engine, so should not be modified.

enum Source
{
    None,                           // Can be used, for clarity, to indicate a combiner stage doesn't use a particular operand.
    PrimaryColor,
    // Note that lighting colours are not present, because lighting is calculated by Unity.
    Texture0,
    Texture1,
    Texture2,
    Texture3,
    PreviousBuffer,
    Constant,
    Previous
};

enum Operand
{
    SrcColor,                       // RGB 			Not permitted for alpha combiners.
    OneMinusSrcColor,               // 1 - RGB		Not permitted for alpha combiners.
    SrcAlpha,						// A
    OneMinusSrcAlpha,				// 1 - A
    SrcRed,							// R
    OneMinusSrcRed,					// 1 - R
    SrcGreen,						// G
    OneMinusSrcGreen,				// 1 - G
    SrcBlue,						// B
    OneMinusSrcBlue					// 1 - B
};

enum Function
{
    Replace,						// A
    Modulate,						// A x B
    Add,							// A + B
    AddSigned,						// A + B - 0.5
    Interpolate,					// A x C + B x (1 - C)
    Subtract,						// A - B
    Dot3_RGB,                       // RGB <- Dot (A, B)  Not permitted for alpha combiners.
    Dot3_RGBA,                      // RGBA <- Dot (A, B)  Not permitted for alpha combiners.
    MultAdd,						// (A x B) + C
    AddMult							// (A + B) x C
};

enum Scale
{
    One,
    Two,
    Four
};

enum Comparison
{
    Disable,
    Never,
    Less,
    Equal,
    LEQual,
    Greater,
    NotEqual,
    GEqual,
    Always
};

struct AlphaTesting
{
    int             comparison;
    const char*     propertyName;
    float           value;
};

struct Combiner
{
    unsigned char   source[3];      // Source
    unsigned char   operand[3];     // Operand (SrcColor and OneMinusSrcColor not permitted for alpha)
    unsigned char   function;       // Function (Dot3_RGB not permitted for alpha)
    unsigned char   scale;          // Scale
};

struct Stage
{
    Combiner        color;
    Combiner        alpha;
    const char*     textureName;
    const char*     propertyName;
    float           propertyValue[4];
};

struct TextureCombinerOverride
{
    // The name of the shader to override.
    const char*     shaderName;
    
    // Some shaders are instantiated multiple times with different combiner names.
    // If you need to override specific instances, you can specify its name here.
    const char*     combinerName;

    // How alpha-testing is performed.
    AlphaTesting    alphaTesting;

    // Up-to six combiner stages.
    Stage           stages[6];
};

/*
    In the following override, we'll add three textures together.

    There are a number of differences between Unity's texture combiners (which were designed to reflect texture
    combiners on other hardware) and the Nintendo 3DS's texture combiners.  Some of these differences require
    creative workarounds to make them compatible.  For example, Unity's texture combiner support only allows us
    to specifiy one texture per combiner stage, whereas the 3DS's texture combiner stages can address up to
    three textures in any of their combiner stages.
    (Technically four, but the fourth one is a procedural texture which is not supported by this system)

    Therefore, in order to coax all three textures through Unity's shader pipeline, it is neccessary to include
    three stages in the combiner, and specify one texture per stage.  To reiterate, we only have to do this in
    order to maintain the link between the textures and the shader.  It doesn't affect your ability to use any
    of the texture inputs in any of the combiner stages.
*/ 

// The name of this variable is significant; it must also be "static const".
// Only one override is provided in this example, but note that g_TextureCombinerOverrides is an array, so you can provide as many as you want.
static const TextureCombinerOverride g_TextureCombinerOverrides[] =
{
    /*{
        "AddThreeTextures",         // shaderName
        "",                         // combinerName
        { Greater, NULL, 0.0f },    // alphaTesting

        {
            // Stage 1.
            {
                // color
                Texture0, None, None,
                SrcColor, SrcColor, SrcColor,
                Replace,
                One,

                // alpha
                Texture0, None, None,
                SrcAlpha, SrcAlpha, SrcAlpha,
                Replace,
                One,

                // textureName.  This specifies "Texture0"
                "_TextureA",
            },

            // Stage 2.
            {
                // color
                Previous, Texture1, None,
                SrcColor, SrcColor, SrcColor,
                Add,
                One,

                // alpha
                Previous, None, None,
                SrcAlpha, SrcAlpha, SrcAlpha,
                Replace,
                One,

                // textureName.  This specifies "Texture1"
                "_TextureB",
            },

            // Stage 3.
            {
                // color
                Previous, Texture2, None,
                SrcColor, SrcColor, SrcColor,
                Add,
                One,

                // alpha
                Previous, None, None,
                SrcAlpha, SrcAlpha, SrcAlpha,
                Replace,
                One,

                // textureName.  This specifies "Texture2"
                "_TextureC",
            },

            // You can provide up to six stages, or else you must terminate the list like this.
            { None }
        },
    },*/

	{
		"N3DS/Terrain/Builtin", // Shader name
		"", // Combiner name
		Greater, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner
				Texture0, Texture1, Texture2,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Texture0, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_Splat0",
			},

			{
				// color combiner
				Previous, Previous, Previous,
				SrcColor, SrcColor, SrcColor,
				Replace,
				One,
				// alpha combiner
				Previous, Previous, Previous,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_Splat1",
			},

			{
				// color combiner
				Previous, Previous, Previous,
				SrcColor, SrcColor, SrcColor,
				Replace,
				One,
				// alpha combiner
				Previous, Previous, Previous,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_Control",
			},

			{
				None
			}
		},
	},
	
	{
		"N3DS/Effects/Shield (Texture)", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner // First should be Constant
				Texture0, PrimaryColor, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				PrimaryColor, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},
	
	{
		"N3DS/Unlit/PulsarIllumination", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner 
				PrimaryColor, Texture0, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Previous, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Unlit/PulsarIllumination (Bright)", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner 
				Texture0, None, None,
				SrcColor, SrcColor, SrcAlpha,
				Replace,
				Two,
				// alpha combiner
				Previous, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				// color combiner 
				PrimaryColor, Previous, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Previous, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Unlit/PulsarIllumination (Bright) Position", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner 
				Texture0, None, None,
				SrcColor, SrcColor, SrcAlpha,
				Replace,
				Two,
				// alpha combiner
				Previous, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				// color combiner 
				PrimaryColor, Previous, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Previous, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Unlit/Self Illumination (Adjustable)", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner
				Texture0, None, None,
				SrcColor, SrcColor, SrcColor,
				Replace,
				Two,
				// alpha combiner
				Texture0, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				Two,
				"_MainTex",
			},

			{
				// color combiner 
				PrimaryColor, Previous, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				PrimaryColor, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Effects/Shiny Ghost (Texture)", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner
				Texture0, PrimaryColor, None,
				SrcColor, SrcColor, SrcColor,
				Modulate,
				One,
				// alpha combiner
				Texture0, PrimaryColor, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Modulate,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Effects/Shiny Ghost (Texture-Player)", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner
				Texture0, PrimaryColor, None,
				SrcColor, SrcColor, SrcColor,
				Add,
				One,
				// alpha combiner
				PrimaryColor, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Effects/Dungeon Geometry", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner
				Texture0, PrimaryColor, None,
				SrcColor, SrcColor, SrcColor,
				Add,
				One,
				// alpha combiner
				Texture0, PrimaryColor, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Add,
				One,
				"_MainTex",
			},

			{
				// color combiner
				Previous, PrimaryColor, None,
				SrcColor, SrcColor, SrcColor,
				Add,
				One,
				// alpha combiner
				Previous, PrimaryColor, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Add,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},
	
	{
		"N3DS/Effects/Ghost (Texture)", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner 
				Texture0, PrimaryColor, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Texture0, PrimaryColor, Texture0,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Interpolate,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Effects/Ghost (Texture) NoCull", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner 
				Texture0, PrimaryColor, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Texture0, PrimaryColor, Texture0,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Interpolate,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},

	{
		"N3DS/Effects/Ghost Door", // Shader name
		"", // Combiner name
		Disable, NULL, 0.0f, // Alpha testing
		{
			{
				// color combiner 
				PrimaryColor, PrimaryColor, Texture0,
				SrcColor, SrcColor, SrcAlpha,
				Interpolate,
				One,
				// alpha combiner
				Texture0, None, None,
				SrcAlpha, SrcAlpha, SrcAlpha,
				Replace,
				One,
				"_MainTex",
			},

			{
				None
			}
		},
	},
};
