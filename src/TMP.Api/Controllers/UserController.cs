using Microsoft.AspNetCore.Mvc;
using TMP.Application.UseCases.User.Login;
using TMP.Application.UseCases.User.Register;
using TMP.Communication.Requests.User;
using TMP.Communication.Responses.Errors;
using TMP.Communication.Responses.User;

namespace TMP.Api.Controllers;
[Route("api/user")]
[ApiController]
public class UserController : ControllerBase
{
    [HttpPost]
    [Route("register-user")]
    [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterUser(
        [FromServices] IRegisterUserUseCase useCase,
        [FromBody] RegisterUsuarioDto request)
    {
        var response  = await useCase.ExecutarRegistro(request);

        return Created(string.Empty, response);
    }

    [HttpPost]
    [Route("login")]
    [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(
        [FromServices] ILoginUserUseCase useCase,
        [FromBody] LoginUsuarioDto request)
    {
        var response = await useCase.ExecutarLogin(request);
        return Ok(response);
    }

}
