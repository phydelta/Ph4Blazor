using Phydelta.Ph4Blazor.Demo.Client.Textos;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios;

/// <summary>
/// Wizard data: account, personal data and billing. Only attributes without
/// reflection over other types; the password confirmation and the terms are checked by
/// <see cref="ValidadorDelAlta"/>. Without a validator in the form (examples without validation), nothing blocks.
/// </summary>
public sealed class AltaEnPasos
{
    // Account

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeUsuario))]
    public string? Nombre { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeTuEmail))]
    [EmailAddress(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EmailNoValido))]
    public string? Email { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeContrasena))]
    public string? Clave { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.RepiteContrasena))]
    public string? ConfirmarClave { get; set; }

    // Unchecked initially (in the reference template it is checked): in Static SSR an unchecked box is not
    // sent and the model's default value would remain.
    public bool Acepto { get; set; }

    // Personal data

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? Genero { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? Telefono { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public DateOnly? FechaDeNacimiento { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? Direccion { get; set; }

    // Billing

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? NumeroDeTarjeta { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? Titular { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? Pais { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? CodigoPostal { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public string? Caducidad { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    [RegularExpression(@"^\d{3}$", ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CvvTresCifras))]
    public string? Cvv { get; set; }

    /// <summary>Proper names that are the same in both languages: they are not translated (they go with <c>translate="no"</c>).</summary>
    public static bool EsNombrePropio(string pais) => pais == "El Salvador";

    /// <summary>Countries in the billing list (those of the original example).</summary>
    public static readonly string[] Paises =
    [
        "Afghanistan", "Albania", "Algeria", "American Samoa", "Andorra", "Angola", "Anguilla", "Antarctica",
        "Antigua and Barbuda", "Argentina", "Armenia", "Aruba", "Australia", "Austria", "Azerbaijan", "Bahamas", "Bahrain",
        "Bangladesh", "Barbados", "Belarus", "Belgium", "Belize", "Benin", "Bermuda", "Bhutan", "Bolivia",
        "Bosnia and Herzegowina", "Botswana", "Bouvet Island", "Brazil", "British Indian Ocean Territory",
        "Brunei Darussalam", "Bulgaria", "Burkina Faso", "Burundi", "Cambodia", "Cameroon", "Canada", "Cape Verde",
        "Cayman Islands", "Central African Republic", "Chad", "Chile", "China", "Christmas Island",
        "Cocos (Keeling) Islands", "Colombia", "Comoros", "Congo", "Congo, the Democratic Republic of the", "Cook Islands",
        "Costa Rica", "Cote d'Ivoire", "Croatia (Hrvatska)", "Cuba", "Cyprus", "Czech Republic", "Denmark", "Djibouti",
        "Dominica", "Dominican Republic", "East Timor", "Ecuador", "Egypt", "El Salvador", "Equatorial Guinea", "Eritrea",
        "Estonia", "Ethiopia", "Falkland Islands (Malvinas)", "Faroe Islands", "Fiji", "Finland", "France",
        "France Metropolitan", "French Guiana", "French Polynesia", "French Southern Territories", "Gabon", "Gambia",
        "Georgia", "Germany", "Ghana", "Gibraltar", "Greece", "Greenland", "Grenada", "Guadeloupe", "Guam", "Guatemala",
        "Guinea", "Guinea-Bissau", "Guyana", "Haiti", "Heard and Mc Donald Islands", "Holy See (Vatican City State)",
        "Honduras", "Hong Kong", "Hungary", "Iceland", "India", "Indonesia", "Iran (Islamic Republic of)", "Iraq",
        "Ireland", "Israel", "Italy", "Jamaica", "Japan", "Jordan", "Kazakhstan", "Kenya", "Kiribati",
        "Korea, Democratic People's Republic of", "Korea, Republic of", "Kuwait", "Kyrgyzstan",
        "Lao, People's Democratic Republic", "Latvia", "Lebanon", "Lesotho", "Liberia", "Libyan Arab Jamahiriya",
        "Liechtenstein", "Lithuania", "Luxembourg", "Macau", "Macedonia, The Former Yugoslav Republic of", "Madagascar",
        "Malawi", "Malaysia", "Maldives", "Mali", "Malta", "Marshall Islands", "Martinique", "Mauritania", "Mauritius",
        "Mayotte", "Mexico", "Micronesia, Federated States of", "Moldova, Republic of", "Monaco", "Mongolia",
        "Montserrat", "Morocco", "Mozambique", "Myanmar", "Namibia", "Nauru", "Nepal", "Netherlands",
        "Netherlands Antilles", "New Caledonia", "New Zealand", "Nicaragua", "Niger", "Nigeria", "Niue", "Norfolk Island",
        "Northern Mariana Islands", "Norway", "Oman", "Pakistan", "Palau", "Panama", "Papua New Guinea", "Paraguay",
        "Peru", "Philippines", "Pitcairn", "Poland", "Portugal", "Puerto Rico", "Qatar", "Reunion", "Romania",
        "Russian Federation", "Rwanda", "Saint Kitts and Nevis", "Saint Lucia", "Saint Vincent and the Grenadines",
        "Samoa", "San Marino", "Sao Tome and Principe", "Saudi Arabia", "Senegal", "Seychelles", "Sierra Leone",
        "Singapore", "Slovakia (Slovak Republic)", "Slovenia", "Solomon Islands", "Somalia", "South Africa",
        "South Georgia and the South Sandwich Islands", "Spain", "Sri Lanka", "St. Helena", "St. Pierre and Miquelon",
        "Sudan", "Suriname", "Svalbard and Jan Mayen Islands", "Swaziland", "Sweden", "Switzerland",
        "Syrian Arab Republic", "Taiwan, Province of China", "Tajikistan", "Tanzania, United Republic of", "Thailand",
        "Togo", "Tokelau", "Tonga", "Trinidad and Tobago", "Tunisia", "Turkey", "Turkmenistan",
        "Turks and Caicos Islands", "Tuvalu", "Uganda", "Ukraine", "United Arab Emirates", "United Kingdom",
        "United States", "United States Minor Outlying Islands", "Uruguay", "Uzbekistan", "Vanuatu", "Venezuela",
        "Vietnam", "Virgin Islands (British)", "Virgin Islands (U.S.)", "Wallis and Futuna Islands", "Western Sahara",
        "Yemen", "Yugoslavia", "Zambia", "Zimbabwe",
    ];
}

/// <summary>
/// Own validator of the wizard: the password confirmation and the terms (in JavaScript it would be done with
/// <c>setCustomValidity</c>). It handles <see cref="EditContext.OnFieldChanged"/>, so the
/// <see cref="Wizard"/> runs it when validating the step (and when typing, with interactivity).
/// </summary>
public sealed class ValidadorDelAlta : ComponentBase, IDisposable
{
    private EditContext? _contexto;
    private ValidationMessageStore? _mensajes;

    [CascadingParameter] private EditContext? CurrentEditContext { get; set; }

    protected override void OnParametersSet()
    {
        if (CurrentEditContext is null)
        {
            throw new InvalidOperationException($"{nameof(ValidadorDelAlta)} tiene que ir dentro de un formulario.");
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
        if (_contexto!.Model is AltaEnPasos alta)
        {
            ValidarConfirmacion(alta);
            ValidarTerminos(alta);
        }
    }

    private void AlCambiar(object? sender, FieldChangedEventArgs e)
    {
        if (_contexto!.Model is not AltaEnPasos alta || !ReferenceEquals(e.FieldIdentifier.Model, alta))
        {
            return;
        }

        switch (e.FieldIdentifier.FieldName)
        {
            case nameof(AltaEnPasos.Clave) or nameof(AltaEnPasos.ConfirmarClave):
                _mensajes!.Clear(_contexto.Field(nameof(AltaEnPasos.ConfirmarClave)));
                ValidarConfirmacion(alta);
                break;
            case nameof(AltaEnPasos.Acepto):
                _mensajes!.Clear(e.FieldIdentifier);
                ValidarTerminos(alta);
                break;
            default:
                return;
        }

        _contexto.NotifyValidationStateChanged();
    }

    private void ValidarConfirmacion(AltaEnPasos alta)
    {
        if (!string.IsNullOrEmpty(alta.ConfirmarClave) && alta.ConfirmarClave != alta.Clave)
        {
            _mensajes!.Add(_contexto!.Field(nameof(AltaEnPasos.ConfirmarClave)), MensajesDeValidacion.ContrasenasNoCoinciden);
        }
    }

    private void ValidarTerminos(AltaEnPasos alta)
    {
        if (!alta.Acepto)
        {
            _mensajes!.Add(_contexto!.Field(nameof(AltaEnPasos.Acepto)), MensajesDeValidacion.AceptaTerminos);
        }
    }

    private void Desuscribir()
    {
        if (_contexto is not null)
        {
            _contexto.OnValidationRequested -= AlValidar;
            _contexto.OnFieldChanged -= AlCambiar;
        }
    }

    public void Dispose() => Desuscribir();
}
