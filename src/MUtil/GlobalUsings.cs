#if NETSTANDARD2_0
global using _string = MUtil.ShimString;
#else
global using _string = string;
#endif