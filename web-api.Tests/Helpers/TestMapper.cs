using AutoMapper;

namespace web_api.Tests.Helpers;

public static class TestMapper
{
    public static IMapper Create() =>
        new MapperConfiguration(cfg => cfg.AddProfile<web_api.Mapper>()).CreateMapper();
}
