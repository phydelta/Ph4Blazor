using System.Globalization;
using Phydelta.Ph4Blazor.Demo.Client.Textos;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios;

/// <summary>
/// Own validator (business rules that do not fit in an attribute) with <see cref="ValidationMessageStore"/>: its
/// messages come out in the <see cref="FormField"/> and in the <see cref="FormValidationSummary"/> just like those of
/// DataAnnotations, and it works in Static SSR (it validates on the POST) and with interactivity.
/// </summary>
public sealed class ValidadorDelRegistro : ComponentBase, IDisposable
{
    private static readonly string[] UsuariosOcupados = ["admin", "root", "mark"];

    private EditContext? _contexto;
    private ValidationMessageStore? _mensajes;

    [CascadingParameter] private EditContext? CurrentEditContext { get; set; }

    protected override void OnParametersSet()
    {
        if (CurrentEditContext is null)
        {
            throw new InvalidOperationException($"{nameof(ValidadorDelRegistro)} tiene que ir dentro de un EditForm.");
        }

        if (ReferenceEquals(CurrentEditContext, _contexto))
        {
            return;
        }

        Desuscribir();
        _contexto = CurrentEditContext;
        _mensajes = new ValidationMessageStore(_contexto);
        _contexto.OnValidationRequested += AlValidar;
        _contexto.OnFieldChanged += AlCambiar;
    }

    private void AlValidar(object? sender, ValidationRequestedEventArgs e)
    {
        _mensajes!.Clear();
        if (_contexto!.Model is Registro registro)
        {
            ValidarUsuario(registro);
            ValidarTerminos(registro);
        }
    }

    private void AlCambiar(object? sender, FieldChangedEventArgs e)
    {
        if (_contexto!.Model is not Registro registro || !ReferenceEquals(e.FieldIdentifier.Model, registro))
        {
            return;
        }

        _mensajes!.Clear(e.FieldIdentifier);
        if (e.FieldIdentifier.FieldName == nameof(Registro.Usuario))
        {
            ValidarUsuario(registro);
        }
        else if (e.FieldIdentifier.FieldName == nameof(Registro.Acepto))
        {
            ValidarTerminos(registro);
        }

        _contexto.NotifyValidationStateChanged();
    }

    private void ValidarUsuario(Registro registro)
    {
        if (registro.Usuario is { } usuario && UsuariosOcupados.Contains(usuario.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            _mensajes!.Add(() => registro.Usuario, string.Format(CultureInfo.CurrentCulture, MensajesDeValidacion.UsuarioYaExiste, usuario));
        }
    }

    private void ValidarTerminos(Registro registro)
    {
        if (!registro.Acepto)
        {
            _mensajes!.Add(() => registro.Acepto, MensajesDeValidacion.AceptaCondiciones);
        }
    }

    private void Desuscribir()
    {
        if (_contexto is not null)
        {
            _contexto.OnValidationRequested -= AlValidar;
            _contexto.OnFieldChanged -= AlCambiar;
            _mensajes?.Clear();
            _contexto = null;
        }
    }

    public void Dispose() => Desuscribir();
}
