namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(
                "Authorization",
                out var token))
            {
                context.Response.StatusCode = 401;

                await context.Response.WriteAsync(
                    "Unauthorized");

                return;
            }

            if (token != "Bearer TechHive123")
            {
                context.Response.StatusCode = 401;

                await context.Response.WriteAsync(
                    "Invalid Token");

                return;
            }

            await _next(context);
        }
    }
}