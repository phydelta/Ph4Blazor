namespace Phydelta.Ph4Blazor.Localization;

/// <summary>
/// Keys of the internal texts of the components (ADR-007): those that <see cref="IPh4Texts.Get(string)"/> and
/// <see cref="Ph4Texts"/> receive, with their value in English and in Spanish in the documentation. They are also the
/// names of the resources of <c>Localization/Ph4Texts.resx</c> (English, neutral culture) and
/// <c>Localization/Ph4Texts.es.resx</c> (Spanish).
/// </summary>
/// <remarks>
/// Texts with <c>{0}</c>/<c>{1}</c> are composite formats that the component fills with
/// <see cref="System.Globalization.CultureInfo.CurrentCulture"/>.
/// </remarks>
public static class Ph4TextKeys
{
    // Common

    /// <summary>"Close" (es: "Cerrar").</summary>
    public const string Close = nameof(Close);

    /// <summary>"Previous" (es: "Anterior").</summary>
    public const string Previous = nameof(Previous);

    /// <summary>"Next" (es: "Siguiente").</summary>
    public const string Next = nameof(Next);

    /// <summary>"Loading..." (es: "Cargando...").</summary>
    public const string Loading = nameof(Loading);

    /// <summary>"More" (es: "Más").</summary>
    public const string More = nameof(More);

    /// <summary>"{0} of {1}" (es: "{0} de {1}").</summary>
    public const string SlideLabel = nameof(SlideLabel);

    /// <summary>"Light" (es: "Claro").</summary>
    public const string ColorSchemeLight = nameof(ColorSchemeLight);

    /// <summary>"Dark" (es: "Oscuro").</summary>
    public const string ColorSchemeDark = nameof(ColorSchemeDark);

    /// <summary>"Auto" (es: "Automático").</summary>
    public const string ColorSchemeAuto = nameof(ColorSchemeAuto);

    // Avatar

    /// <summary>"Online" (es: "En línea").</summary>
    public const string AvatarOnline = nameof(AvatarOnline);

    /// <summary>"Offline" (es: "Desconectado").</summary>
    public const string AvatarOffline = nameof(AvatarOffline);

    /// <summary>"Away" (es: "Ausente").</summary>
    public const string AvatarAway = nameof(AvatarAway);

    /// <summary>"Do not disturb" (es: "No molestar").</summary>
    public const string AvatarDoNotDisturb = nameof(AvatarDoNotDisturb);

    /// <summary>"{0} more" (es: "{0} más").</summary>
    public const string AvatarGroupMore = nameof(AvatarGroupMore);

    // Breadcrumb

    /// <summary>"Breadcrumb" (es: "Ruta de navegación").</summary>
    public const string BreadcrumbAriaLabel = nameof(BreadcrumbAriaLabel);

    // Carousel and Lightbox

    /// <summary>"Carousel" (es: "Carrusel").</summary>
    public const string CarouselAriaLabel = nameof(CarouselAriaLabel);

    /// <summary>"carousel" (es: "carrusel").</summary>
    public const string CarouselRoleDescription = nameof(CarouselRoleDescription);

    /// <summary>"slide" (es: "diapositiva").</summary>
    public const string CarouselSlideRoleDescription = nameof(CarouselSlideRoleDescription);

    /// <summary>"Pause the carousel" (es: "Pausar el carrusel").</summary>
    public const string CarouselPause = nameof(CarouselPause);

    /// <summary>"Resume the carousel" (es: "Reanudar el carrusel").</summary>
    public const string CarouselPlay = nameof(CarouselPlay);

    /// <summary>"Slide {0}" (es: "Diapositiva {0}").</summary>
    public const string CarouselIndicatorLabel = nameof(CarouselIndicatorLabel);

    /// <summary>"Gallery" (es: "Galería").</summary>
    public const string LightboxTitle = nameof(LightboxTitle);

    // Dropdown

    /// <summary>"Toggle dropdown" (es: "Mostrar menú").</summary>
    public const string DropdownSplitLabel = nameof(DropdownSplitLabel);

    // Pagination

    /// <summary>"Pagination" (es: "Paginación").</summary>
    public const string PaginationAriaLabel = nameof(PaginationAriaLabel);

    /// <summary>"Previous page" (es: "Página anterior").</summary>
    public const string PaginationPrevious = nameof(PaginationPrevious);

    /// <summary>"Next page" (es: "Página siguiente").</summary>
    public const string PaginationNext = nameof(PaginationNext);

    /// <summary>"First page" (es: "Primera página").</summary>
    public const string PaginationFirst = nameof(PaginationFirst);

    /// <summary>"Last page" (es: "Última página").</summary>
    public const string PaginationLast = nameof(PaginationLast);

    /// <summary>"Page {0}" (es: "Página {0}").</summary>
    public const string PaginationPage = nameof(PaginationPage);

    // SplitPane

    /// <summary>"Resize panels" (es: "Cambiar el tamaño de los paneles").</summary>
    public const string SplitPaneSeparatorLabel = nameof(SplitPaneSeparatorLabel);

    // Shortcuts

    /// <summary>"Keyboard shortcuts" (es: "Atajos de teclado").</summary>
    public const string HotkeysHelpTitle = nameof(HotkeysHelpTitle);

    /// <summary>"Show keyboard shortcuts" (es: "Mostrar los atajos de teclado").</summary>
    public const string HotkeysHelpHotkeyDescription = nameof(HotkeysHelpHotkeyDescription);

    /// <summary>"There are no active keyboard shortcuts." (es: "No hay atajos de teclado activos.").</summary>
    public const string HotkeysHelpEmpty = nameof(HotkeysHelpEmpty);

    /// <summary>"Action" (es: "Acción").</summary>
    public const string HotkeysHelpDescriptionHeader = nameof(HotkeysHelpDescriptionHeader);

    /// <summary>"Shortcut" (es: "Atajo").</summary>
    public const string HotkeysHelpKeysHeader = nameof(HotkeysHelpKeysHeader);

    // Confirmation dialog

    /// <summary>"Are you sure you want to continue?" (es: "¿Seguro que quieres continuar?").</summary>
    public const string ConfirmTitle = nameof(ConfirmTitle);

    /// <summary>"Confirm" (es: "Confirmar").</summary>
    public const string ConfirmAccept = nameof(ConfirmAccept);

    /// <summary>"Cancel" (es: "Cancelar").</summary>
    public const string ConfirmCancel = nameof(ConfirmCancel);

    /// <summary>"Type {0} to confirm." (es: "Escribe {0} para confirmar.") (<c>{0}</c> is the text to type, in bold).</summary>
    public const string ConfirmTypedTextLabel = nameof(ConfirmTypedTextLabel);

    // Theme

    /// <summary>"Dark mode" (es: "Modo oscuro").</summary>
    public const string ThemeToggleLabel = nameof(ThemeToggleLabel);

    /// <summary>"Theme" (es: "Tema").</summary>
    public const string InputColorSchemeLabel = nameof(InputColorSchemeLabel);

    // Layout and top bar

    /// <summary>"Apps" (es: "Aplicaciones").</summary>
    public const string AppLauncherAriaLabel = nameof(AppLauncherAriaLabel);

    /// <summary>"Toggle navigation" (es: "Mostrar u ocultar el menú").</summary>
    public const string NavbarTogglerAriaLabel = nameof(NavbarTogglerAriaLabel);

    /// <summary>"Top bar" (es: "Barra superior").</summary>
    public const string NavbarTopAriaLabel = nameof(NavbarTopAriaLabel);

    /// <summary>"Main menu" (es: "Menú principal").</summary>
    public const string NavbarVerticalAriaLabel = nameof(NavbarVerticalAriaLabel);

    /// <summary>"Collapsed view" (es: "Vista contraída").</summary>
    public const string NavbarVerticalCollapse = nameof(NavbarVerticalCollapse);

    /// <summary>"Notifications" (es: "Notificaciones").</summary>
    public const string NotificationsTitle = nameof(NotificationsTitle);

    /// <summary>"Notifications" (es: "Notificaciones").</summary>
    public const string NotificationsAriaLabel = nameof(NotificationsAriaLabel);

    /// <summary>"{0} unread" (es: "{0} sin leer").</summary>
    public const string NotificationsUnread = nameof(NotificationsUnread);

    /// <summary>"Mark all as read" (es: "Marcar todas como leídas").</summary>
    public const string NotificationsMarkAll = nameof(NotificationsMarkAll);

    /// <summary>"Mark as read" (es: "Marcar como leída").</summary>
    public const string NotificationsMarkAsRead = nameof(NotificationsMarkAsRead);

    /// <summary>"Mark as unread" (es: "Marcar como no leída").</summary>
    public const string NotificationsMarkAsUnread = nameof(NotificationsMarkAsUnread);

    /// <summary>"Notification actions" (es: "Acciones de la notificación").</summary>
    public const string NotificationsActions = nameof(NotificationsActions);

    /// <summary>"There are no notifications." (es: "No hay notificaciones.").</summary>
    public const string NotificationsEmpty = nameof(NotificationsEmpty);

    /// <summary>"Notification history" (es: "Historial de notificaciones").</summary>
    public const string NotificationsHistory = nameof(NotificationsHistory);

    /// <summary>"Search…" (es: "Buscar…").</summary>
    public const string SearchBoxPlaceholder = nameof(SearchBoxPlaceholder);

    /// <summary>"Search" (es: "Buscar").</summary>
    public const string SearchBoxAriaLabel = nameof(SearchBoxAriaLabel);

    /// <summary>"Clear search" (es: "Borrar la búsqueda").</summary>
    public const string SearchBoxDismiss = nameof(SearchBoxDismiss);

    /// <summary>"Searching…" (es: "Buscando…").</summary>
    public const string SearchBoxSearching = nameof(SearchBoxSearching);

    /// <summary>"No results" (es: "Sin resultados").</summary>
    public const string SearchBoxNoResults = nameof(SearchBoxNoResults);

    /// <summary>"1 result" (es: "1 resultado").</summary>
    public const string SearchBoxCountOne = nameof(SearchBoxCountOne);

    /// <summary>"{0} results" (es: "{0} resultados").</summary>
    public const string SearchBoxCountMany = nameof(SearchBoxCountMany);

    /// <summary>"User account" (es: "Cuenta de usuario").</summary>
    public const string UserDropdownAriaLabel = nameof(UserDropdownAriaLabel);

    /// <summary>"Account: {0}" (es: "Cuenta de {0}").</summary>
    public const string UserDropdownAriaLabelNamed = nameof(UserDropdownAriaLabelNamed);

    /// <summary>"Sign out" (es: "Cerrar sesión").</summary>
    public const string UserDropdownSignOut = nameof(UserDropdownSignOut);

    // Customization panel

    /// <summary>"Theme customizer" (es: "Personalizar el tema").</summary>
    public const string SettingsPanelTitle = nameof(SettingsPanelTitle);

    /// <summary>"Explore different styles according to your preferences" (es: "Prueba distintos estilos según tus preferencias").</summary>
    public const string SettingsPanelSubtitle = nameof(SettingsPanelSubtitle);

    /// <summary>"Reset" (es: "Restablecer").</summary>
    public const string SettingsPanelReset = nameof(SettingsPanelReset);

    /// <summary>"Color scheme" (es: "Esquema de color").</summary>
    public const string SettingsPanelColorScheme = nameof(SettingsPanelColorScheme);

    /// <summary>"Color palette" (es: "Paleta de colores").</summary>
    public const string SettingsPanelPalette = nameof(SettingsPanelPalette);

    /// <summary>"Typography" (es: "Tipografía").</summary>
    public const string SettingsPanelTypography = nameof(SettingsPanelTypography);

    /// <summary>"RTL" (es: "RTL").</summary>
    public const string SettingsPanelRtl = nameof(SettingsPanelRtl);

    /// <summary>"Change the text direction" (es: "Cambia la dirección del texto").</summary>
    public const string SettingsPanelRtlDescription = nameof(SettingsPanelRtlDescription);

    /// <summary>"Navigation type" (es: "Tipo de navegación").</summary>
    public const string SettingsPanelNavigationType = nameof(SettingsPanelNavigationType);

    /// <summary>"Vertical" (es: "Vertical").</summary>
    public const string SettingsPanelVertical = nameof(SettingsPanelVertical);

    /// <summary>"Horizontal" (es: "Horizontal").</summary>
    public const string SettingsPanelHorizontal = nameof(SettingsPanelHorizontal);

    /// <summary>"Combo" (es: "Combo").</summary>
    public const string SettingsPanelCombo = nameof(SettingsPanelCombo);

    /// <summary>"Dual" (es: "Doble").</summary>
    public const string SettingsPanelDual = nameof(SettingsPanelDual);

    /// <summary>"Vertical navbar appearance" (es: "Apariencia del menú lateral").</summary>
    public const string SettingsPanelVerticalNavbarAppearance = nameof(SettingsPanelVerticalNavbarAppearance);

    /// <summary>"Top navbar shape" (es: "Forma de la barra superior").</summary>
    public const string SettingsPanelTopNavbarShape = nameof(SettingsPanelTopNavbarShape);

    /// <summary>"Top navbar appearance" (es: "Apariencia de la barra superior").</summary>
    public const string SettingsPanelTopNavbarAppearance = nameof(SettingsPanelTopNavbarAppearance);

    /// <summary>"Default" (es: "Por defecto").</summary>
    public const string SettingsPanelDefaultOption = nameof(SettingsPanelDefaultOption);

    /// <summary>"Darker" (es: "Oscura").</summary>
    public const string SettingsPanelDarker = nameof(SettingsPanelDarker);

    /// <summary>"Slim" (es: "Estrecha").</summary>
    public const string SettingsPanelSlim = nameof(SettingsPanelSlim);

    /// <summary>"Not available without a vertical navbar (horizontal or dual navigation)." (es: "No disponible sin menú lateral (navegación horizontal o doble).").</summary>
    public const string SettingsPanelVerticalNavbarAppearanceUnavailable = nameof(SettingsPanelVerticalNavbarAppearanceUnavailable);

    /// <summary>"Not available with dual navigation." (es: "No disponible con la navegación doble.").</summary>
    public const string SettingsPanelTopNavbarShapeUnavailable = nameof(SettingsPanelTopNavbarShapeUnavailable);

    /// <summary>"Customize" (es: "Personalizar").</summary>
    public const string SettingsPanelToggle = nameof(SettingsPanelToggle);

    /// <summary>"Customize the theme" (es: "Personalizar el tema").</summary>
    public const string SettingsPanelToggleLabel = nameof(SettingsPanelToggleLabel);

    // Error pages

    /// <summary>"Go to home" (es: "Ir al inicio").</summary>
    public const string ErrorPageHome = nameof(ErrorPageHome);

    /// <summary>"Access forbidden!" (es: "¡Acceso prohibido!").</summary>
    public const string ErrorPageTitle403 = nameof(ErrorPageTitle403);

    /// <summary>"Page not found!" (es: "¡Página no encontrada!").</summary>
    public const string ErrorPageTitle404 = nameof(ErrorPageTitle404);

    /// <summary>"Unexpected error!" (es: "¡Error inesperado!").</summary>
    public const string ErrorPageTitle500 = nameof(ErrorPageTitle500);

    /// <summary>"Something went wrong!" (es: "¡Algo ha ido mal!").</summary>
    public const string ErrorPageTitle = nameof(ErrorPageTitle);

    /// <summary>"You don't have permission to view this page." (es: "No tienes permiso para ver esta página.").</summary>
    public const string ErrorPageText403 = nameof(ErrorPageText403);

    /// <summary>"The page you are looking for doesn't exist or has been moved." (es: "La página que buscas no existe o se ha movido.").</summary>
    public const string ErrorPageText404 = nameof(ErrorPageText404);

    /// <summary>"A server error occurred. Please try again later." (es: "Se ha producido un error en el servidor. Inténtalo de nuevo más tarde.").</summary>
    public const string ErrorPageText500 = nameof(ErrorPageText500);

    /// <summary>"The request could not be completed." (es: "No se ha podido completar la petición.").</summary>
    public const string ErrorPageText = nameof(ErrorPageText);

    // Forms (#19, #20)

    /// <summary>"Decrease" (es: "Disminuir").</summary>
    public const string QuantityDecrease = nameof(QuantityDecrease);

    /// <summary>"Increase" (es: "Aumentar").</summary>
    public const string QuantityIncrease = nameof(QuantityIncrease);

    /// <summary>"The {0} field must be a number." (es: "El campo {0} tiene que ser un número.").</summary>
    public const string ValidationNumber = nameof(ValidationNumber);

    // Authentication

    /// <summary>"or use your email" (es: "o usa tu email").</summary>
    public const string AuthDivider = nameof(AuthDivider);

    /// <summary>"Email" (es: "Email").</summary>
    public const string AuthEmail = nameof(AuthEmail);

    /// <summary>"name@example.com" (es: "nombre@ejemplo.com").</summary>
    public const string AuthEmailPlaceholder = nameof(AuthEmailPlaceholder);

    /// <summary>"Password" (es: "Contraseña").</summary>
    public const string AuthPassword = nameof(AuthPassword);

    /// <summary>"Show password" (es: "Mostrar contraseña").</summary>
    public const string AuthShowPassword = nameof(AuthShowPassword);

    /// <summary>"Sign in" (es: "Iniciar sesión").</summary>
    public const string SignInTitle = nameof(SignInTitle);

    /// <summary>"Get access to your account" (es: "Accede a tu cuenta").</summary>
    public const string SignInSubtitle = nameof(SignInSubtitle);

    /// <summary>"Sign in" (es: "Iniciar sesión").</summary>
    public const string SignInSubmit = nameof(SignInSubmit);

    /// <summary>"Remember me" (es: "Recordarme").</summary>
    public const string SignInRememberMe = nameof(SignInRememberMe);

    /// <summary>"Forgot password?" (es: "¿Has olvidado tu contraseña?").</summary>
    public const string SignInForgotPassword = nameof(SignInForgotPassword);

    /// <summary>"Create an account" (es: "Crear una cuenta").</summary>
    public const string SignInSignUp = nameof(SignInSignUp);

    /// <summary>"Sign up" (es: "Crear cuenta").</summary>
    public const string SignUpTitle = nameof(SignUpTitle);

    /// <summary>"Create your account today" (es: "Crea tu cuenta hoy mismo").</summary>
    public const string SignUpSubtitle = nameof(SignUpSubtitle);

    /// <summary>"Sign up" (es: "Crear cuenta").</summary>
    public const string SignUpSubmit = nameof(SignUpSubmit);

    /// <summary>"Name" (es: "Nombre").</summary>
    public const string SignUpName = nameof(SignUpName);

    /// <summary>"Confirm password" (es: "Confirmar contraseña").</summary>
    public const string SignUpConfirmPassword = nameof(SignUpConfirmPassword);

    /// <summary>"I accept the terms and privacy policy" (es: "Acepto los términos y la política de privacidad").</summary>
    public const string SignUpTerms = nameof(SignUpTerms);

    /// <summary>"Sign in to an existing account" (es: "Iniciar sesión con una cuenta existente").</summary>
    public const string SignUpSignIn = nameof(SignUpSignIn);

    /// <summary>"Forgot your password?" (es: "¿Has olvidado tu contraseña?").</summary>
    public const string ForgotPasswordTitle = nameof(ForgotPasswordTitle);

    /// <summary>"Enter your email and we'll send you a link to reset it" (es: "Escribe tu email y te enviaremos un enlace para restablecerla").</summary>
    public const string ForgotPasswordSubtitle = nameof(ForgotPasswordSubtitle);

    /// <summary>"Send" (es: "Enviar").</summary>
    public const string ForgotPasswordSubmit = nameof(ForgotPasswordSubmit);

    /// <summary>"Still having problems?" (es: "¿Sigues teniendo problemas?").</summary>
    public const string ForgotPasswordHelp = nameof(ForgotPasswordHelp);

    /// <summary>"New password" (es: "Nueva contraseña").</summary>
    public const string ResetPasswordTitle = nameof(ResetPasswordTitle);

    /// <summary>"Type your new password" (es: "Escribe tu nueva contraseña").</summary>
    public const string ResetPasswordSubtitle = nameof(ResetPasswordSubtitle);

    /// <summary>"Set password" (es: "Guardar contraseña").</summary>
    public const string ResetPasswordSubmit = nameof(ResetPasswordSubmit);

    /// <summary>"New password" (es: "Nueva contraseña").</summary>
    public const string ResetPasswordPassword = nameof(ResetPasswordPassword);

    /// <summary>"Confirm the new password" (es: "Confirma la nueva contraseña").</summary>
    public const string ResetPasswordConfirmPassword = nameof(ResetPasswordConfirmPassword);

    /// <summary>"Enter the verification code" (es: "Introduce el código de verificación").</summary>
    public const string TwoFactorTitle = nameof(TwoFactorTitle);

    /// <summary>"We've sent you a {0}-digit code by email." (es: "Te hemos enviado un código de {0} dígitos por email.").</summary>
    public const string TwoFactorSubtitle = nameof(TwoFactorSubtitle);

    /// <summary>"Verify" (es: "Verificar").</summary>
    public const string TwoFactorSubmit = nameof(TwoFactorSubmit);

    /// <summary>"Verification code" (es: "Código de verificación").</summary>
    public const string TwoFactorCode = nameof(TwoFactorCode);

    /// <summary>"Digit {0} of {1}" (es: "Dígito {0} de {1}").</summary>
    public const string TwoFactorDigit = nameof(TwoFactorDigit);

    /// <summary>"Don't ask again on this device" (es: "No volver a preguntar en este dispositivo").</summary>
    public const string TwoFactorRememberDevice = nameof(TwoFactorRememberDevice);

    /// <summary>"Didn't receive the code?" (es: "¿No has recibido el código?").</summary>
    public const string TwoFactorResend = nameof(TwoFactorResend);

    /// <summary>"Session locked" (es: "Sesión bloqueada").</summary>
    public const string LockScreenTitle = nameof(LockScreenTitle);

    /// <summary>"Enter your password to unlock" (es: "Escribe tu contraseña para volver a entrar").</summary>
    public const string LockScreenSubtitle = nameof(LockScreenSubtitle);

    /// <summary>"Unlock" (es: "Desbloquear").</summary>
    public const string LockScreenSubmit = nameof(LockScreenSubmit);

    /// <summary>"Hi" (es: "Hola").</summary>
    public const string LockScreenGreeting = nameof(LockScreenGreeting);

    /// <summary>"Come back soon!" (es: "¡Vuelve pronto!").</summary>
    public const string SignOutTitle = nameof(SignOutTitle);

    /// <summary>"Thanks for visiting. You have signed out successfully." (es: "Gracias por tu visita. Has cerrado la sesión correctamente.").</summary>
    public const string SignOutText = nameof(SignOutText);

    /// <summary>"Go to sign in" (es: "Ir a iniciar sesión").</summary>
    public const string SignOutSignIn = nameof(SignOutSignIn);

    /// <summary>"Sign out" (es: "Cerrar sesión").</summary>
    public const string SignOutSubmit = nameof(SignOutSubmit);

    // Validation of the authentication forms

    /// <summary>"Enter your email." (es: "Escribe tu email.").</summary>
    public const string ValidationEmailRequired = nameof(ValidationEmailRequired);

    /// <summary>"The email is not valid." (es: "El email no es válido.").</summary>
    public const string ValidationEmailInvalid = nameof(ValidationEmailInvalid);

    /// <summary>"Enter your password." (es: "Escribe tu contraseña.").</summary>
    public const string ValidationPasswordRequired = nameof(ValidationPasswordRequired);

    /// <summary>"Enter your name." (es: "Escribe tu nombre.").</summary>
    public const string ValidationNameRequired = nameof(ValidationNameRequired);

    /// <summary>"Enter a password." (es: "Escribe una contraseña.").</summary>
    public const string ValidationNewPasswordRequired = nameof(ValidationNewPasswordRequired);

    /// <summary>"Repeat the password." (es: "Repite la contraseña.").</summary>
    public const string ValidationConfirmPasswordRequired = nameof(ValidationConfirmPasswordRequired);

    /// <summary>"Enter the new password." (es: "Escribe la nueva contraseña.").</summary>
    public const string ValidationResetPasswordRequired = nameof(ValidationResetPasswordRequired);

    /// <summary>"Repeat the new password." (es: "Repite la nueva contraseña.").</summary>
    public const string ValidationResetConfirmPasswordRequired = nameof(ValidationResetConfirmPasswordRequired);

    /// <summary>"The passwords don't match." (es: "Las contraseñas no coinciden.").</summary>
    public const string ValidationPasswordMismatch = nameof(ValidationPasswordMismatch);

    /// <summary>"You have to accept the terms." (es: "Tienes que aceptar los términos.").</summary>
    public const string ValidationTermsRequired = nameof(ValidationTermsRequired);

    /// <summary>"Enter the verification code." (es: "Escribe el código de verificación.").</summary>
    public const string ValidationCodeRequired = nameof(ValidationCodeRequired);

    /// <summary>"The code must have {0} digits." (es: "El código tiene que tener {0} dígitos.").</summary>
    public const string ValidationCodeLength = nameof(ValidationCodeLength);

    // Wizard (#24)

    /// <summary>"Finish" (es: "Finalizar"): button for the last step.</summary>
    public const string WizardFinish = nameof(WizardFinish);

    /// <summary>"Skip" (es: "Saltar"): button for an optional step.</summary>
    public const string WizardSkip = nameof(WizardSkip);

    /// <summary>"Optional" (es: "Opcional"): text under the title of an optional step.</summary>
    public const string WizardOptional = nameof(WizardOptional);

    /// <summary>"Start over" (es: "Volver a empezar").</summary>
    public const string WizardStartOver = nameof(WizardStartOver);

    /// <summary>"Form steps" (es: "Pasos del formulario"): accessible name of the progress indicator.</summary>
    public const string WizardProgressLabel = nameof(WizardProgressLabel);

    /// <summary>"Step {0} of {1}: {2}" (es: "Paso {0} de {1}: {2}"): accessible name of the button of a step.</summary>
    public const string WizardStepLabel = nameof(WizardStepLabel);

    /// <summary>"{0}, completed" (es: "{0}, completado").</summary>
    public const string WizardStepCompleted = nameof(WizardStepCompleted);

    /// <summary>"{0}, optional" (es: "{0}, opcional").</summary>
    public const string WizardStepOptional = nameof(WizardStepOptional);

    // DatePicker (#22)

    /// <summary>"Choose date" (es: "Elegir fecha").</summary>
    public const string DatePickerChooseDate = nameof(DatePickerChooseDate);

    /// <summary>"Choose dates" (es: "Elegir fechas").</summary>
    public const string DatePickerChooseDates = nameof(DatePickerChooseDates);

    /// <summary>"Choose time" (es: "Elegir hora").</summary>
    public const string DatePickerChooseTime = nameof(DatePickerChooseTime);

    /// <summary>"Previous month" (es: "Mes anterior").</summary>
    public const string DatePickerPreviousMonth = nameof(DatePickerPreviousMonth);

    /// <summary>"Next month" (es: "Mes siguiente").</summary>
    public const string DatePickerNextMonth = nameof(DatePickerNextMonth);

    /// <summary>"Year" (es: "Año").</summary>
    public const string DatePickerYear = nameof(DatePickerYear);

    /// <summary>"Hour" (es: "Hora").</summary>
    public const string DatePickerHour = nameof(DatePickerHour);

    /// <summary>"Minutes" (es: "Minutos").</summary>
    public const string DatePickerMinute = nameof(DatePickerMinute);

    /// <summary>"Today" (es: "Hoy").</summary>
    public const string DatePickerToday = nameof(DatePickerToday);

    /// <summary>"Now" (es: "Ahora").</summary>
    public const string DatePickerNow = nameof(DatePickerNow);

    /// <summary>"Clear" (es: "Borrar").</summary>
    public const string DatePickerClear = nameof(DatePickerClear);

    /// <summary>"to" (es: "a") (between the two dates of a range: "9/11/2026 to 15/11/2026").</summary>
    public const string DatePickerRangeSeparator = nameof(DatePickerRangeSeparator);

    /// <summary>"End" (es: "Fin") (the second field of a range in Static SSR).</summary>
    public const string DatePickerRangeEnd = nameof(DatePickerRangeEnd);

    /// <summary>"The {0} field must be a date." (es: "El campo {0} tiene que ser una fecha.").</summary>
    public const string ValidationDate = nameof(ValidationDate);

    /// <summary>"The {0} field must be a time." (es: "El campo {0} tiene que ser una hora.").</summary>
    public const string ValidationTime = nameof(ValidationTime);

    /// <summary>"The date in the {0} field is not available." (es: "La fecha del campo {0} no está disponible.").</summary>
    public const string ValidationDateUnavailable = nameof(ValidationDateUnavailable);

    // FileDropZone, Rating and RangeSlider (#23)

    /// <summary>"Drop your files here" (es: "Suelta aquí tus ficheros").</summary>
    public const string FileDropZoneMessage = nameof(FileDropZoneMessage);

    /// <summary>"Drop your file here" (es: "Suelta aquí tu fichero").</summary>
    public const string FileDropZoneMessageSingle = nameof(FileDropZoneMessageSingle);

    /// <summary>"Change picture" (es: "Cambiar imagen").</summary>
    public const string FileDropZoneChange = nameof(FileDropZoneChange);

    /// <summary>"Remove {0}" (es: "Quitar {0}").</summary>
    public const string FileDropZoneRemove = nameof(FileDropZoneRemove);

    /// <summary>"Cancel uploading {0}" (es: "Cancelar la subida de {0}").</summary>
    public const string FileDropZoneCancel = nameof(FileDropZoneCancel);

    /// <summary>"{0} progress" (es: "Progreso de {0}").</summary>
    public const string FileDropZoneProgress = nameof(FileDropZoneProgress);

    /// <summary>"File type not allowed." (es: "Tipo de fichero no admitido.").</summary>
    public const string FileDropZoneRejectedType = nameof(FileDropZoneRejectedType);

    /// <summary>"The file exceeds the maximum size ({0})." (es: "El fichero supera el tamaño máximo ({0}).").</summary>
    public const string FileDropZoneRejectedSize = nameof(FileDropZoneRejectedSize);

    /// <summary>"Only {0} files are allowed." (es: "Solo se admiten {0} ficheros.").</summary>
    public const string FileDropZoneRejectedCount = nameof(FileDropZoneRejectedCount);

    /// <summary>"Upload canceled." (es: "Subida cancelada.").</summary>
    public const string FileDropZoneCanceled = nameof(FileDropZoneCanceled);

    /// <summary>"The file could not be uploaded." (es: "No se ha podido subir el fichero.").</summary>
    public const string FileDropZoneFailed = nameof(FileDropZoneFailed);

    /// <summary>"{0} of {1}" (es: "{0} de {1}").</summary>
    public const string RatingValue = nameof(RatingValue);

    /// <summary>"Rating: {0} of {1}" (es: "Valoración: {0} de {1}").</summary>
    public const string RatingSummary = nameof(RatingSummary);

    /// <summary>"Minimum" (es: "Mínimo").</summary>
    public const string RangeSliderLower = nameof(RangeSliderLower);

    /// <summary>"Maximum" (es: "Máximo").</summary>
    public const string RangeSliderUpper = nameof(RangeSliderUpper);

    // Select and MultiSelect (#21)

    /// <summary>"No results found" (es: "Sin resultados").</summary>
    public const string SelectNoResults = nameof(SelectNoResults);

    /// <summary>"No choices to choose from" (es: "No hay más opciones").</summary>
    public const string SelectNoChoices = nameof(SelectNoChoices);

    /// <summary>"Searching…" (es: "Buscando…").</summary>
    public const string SelectSearching = nameof(SelectSearching);

    /// <summary>"Type at least {0} characters" (es: "Escribe al menos {0} caracteres").</summary>
    public const string SelectMinLength = nameof(SelectMinLength);

    /// <summary>"Add &quot;{0}&quot;" (es: "Añadir «{0}»"): option to create a tag with the typed text.</summary>
    public const string SelectCreate = nameof(SelectCreate);

    /// <summary>"Only {0} values can be added" (es: "Solo puedes elegir {0}").</summary>
    public const string SelectMaxItems = nameof(SelectMaxItems);

    /// <summary>"Remove {0}" (es: "Quitar {0}"): accessible name of the button of each tag.</summary>
    public const string SelectRemoveItem = nameof(SelectRemoveItem);

    /// <summary>"Clear selection" (es: "Borrar la selección").</summary>
    public const string SelectClear = nameof(SelectClear);

    /// <summary>"The {0} field is not valid." (es: "El campo {0} no tiene un valor válido.").</summary>
    public const string ValidationSelect = nameof(ValidationSelect);

    // Differences (#69): DiffView and MergeView

    /// <summary>"Differences" (es: "Diferencias"): accessible name of the region of a DiffView.</summary>
    public const string DiffLabel = nameof(DiffLabel);

    /// <summary>"Original" (es: "Original"): default title of the column of the original text.</summary>
    public const string DiffOldTitle = nameof(DiffOldTitle);

    /// <summary>"Modified" (es: "Modificado"): default title of the column of the new text.</summary>
    public const string DiffNewTitle = nameof(DiffNewTitle);

    /// <summary>"Added" (es: "Añadida"): hidden text of an added line.</summary>
    public const string DiffInserted = nameof(DiffInserted);

    /// <summary>"Deleted" (es: "Eliminada"): hidden text of a removed line.</summary>
    public const string DiffDeleted = nameof(DiffDeleted);

    /// <summary>"Added: {0}. Removed: {1}." (es: "Añadidas: {0}. Eliminadas: {1}."): line summary for screen readers.</summary>
    public const string DiffStatsSummary = nameof(DiffStatsSummary);

    /// <summary>"No changes" (es: "Sin cambios"): message when the texts are the same.</summary>
    public const string DiffNoChanges = nameof(DiffNoChanges);

    /// <summary>"{0} unchanged lines" (es: "{0} líneas sin cambios"): button for a collapsed section.</summary>
    public const string DiffHiddenLines = nameof(DiffHiddenLines);

    /// <summary>"View" (es: "Vista"): name of the button group used to switch views.</summary>
    public const string DiffModeLabel = nameof(DiffModeLabel);

    /// <summary>"Side by side" (es: "Lado a lado"): button for the side-by-side view.</summary>
    public const string DiffSideBySide = nameof(DiffSideBySide);

    /// <summary>"Unified" (es: "Unificada"): button for the unified view.</summary>
    public const string DiffUnified = nameof(DiffUnified);

    /// <summary>"Three-way merge" (es: "Combinación a tres vías"): accessible name of the region of a MergeView.</summary>
    public const string MergeLabel = nameof(MergeLabel);

    /// <summary>"Common base" (es: "Base"): default title of the base column.</summary>
    public const string MergeBaseTitle = nameof(MergeBaseTitle);

    /// <summary>"Left" (es: "Izquierda"): default title of the left column.</summary>
    public const string MergeLeftTitle = nameof(MergeLeftTitle);

    /// <summary>"Right" (es: "Derecha"): default title of the right column.</summary>
    public const string MergeRightTitle = nameof(MergeRightTitle);

    /// <summary>"Conflict {0} of {1}" (es: "Conflicto {0} de {1}"): accessible name of the bar of a conflict.</summary>
    public const string MergeConflictLabel = nameof(MergeConflictLabel);

    /// <summary>"In conflict" (es: "En conflicto"): hidden text of a conflicting line.</summary>
    public const string MergeInConflict = nameof(MergeInConflict);

    /// <summary>"Discarded" (es: "Descartada"): hidden text of a discarded line.</summary>
    public const string MergeDiscarded = nameof(MergeDiscarded);

    /// <summary>"Use {0}" (es: "Usar {0}"): button to choose a side ({0}, its title).</summary>
    public const string MergeUse = nameof(MergeUse);

    /// <summary>"Use both" (es: "Usar ambas"): button to keep both sides.</summary>
    public const string MergeUseBoth = nameof(MergeUseBoth);

    /// <summary>"{0} unresolved conflicts" (es: "{0} conflictos sin resolver"): state with several conflicts to resolve.</summary>
    public const string MergeUnresolved = nameof(MergeUnresolved);

    /// <summary>"One unresolved conflict" (es: "Un conflicto sin resolver"): state with one conflict to resolve.</summary>
    public const string MergeUnresolvedOne = nameof(MergeUnresolvedOne);

    /// <summary>"All conflicts resolved" (es: "Todos los conflictos resueltos"): state with all conflicts resolved.</summary>
    public const string MergeResolved = nameof(MergeResolved);

    /// <summary>"No conflicts" (es: "Sin conflictos"): state when there are no conflicts.</summary>
    public const string MergeNoConflicts = nameof(MergeNoConflicts);

    /// <summary>"Result" (es: "Resultado"): title of the result panel.</summary>
    public const string MergeResultTitle = nameof(MergeResultTitle);

    // Visualization (#32)

    /// <summary>"Tree" (es: "Árbol"): default accessible name of a <c>TreeView</c>.</summary>
    public const string TreeViewLabel = nameof(TreeViewLabel);

    /// <summary>"Nothing to show" (es: "No hay nada que mostrar"): default title of an <c>EmptyState</c>.</summary>
    public const string EmptyStateTitle = nameof(EmptyStateTitle);

    // Tables (#31)

    /// <summary>"Search the table" (es: "Buscar en la tabla"): accessible name of the search field.</summary>
    public const string DataTableSearchLabel = nameof(DataTableSearchLabel);

    /// <summary>"{0} to {1} of {2} items" (es: "{0} a {1} de {2} elementos"): summary of the visible rows.</summary>
    public const string DataTableInfo = nameof(DataTableInfo);

    /// <summary>"View all" (es: "Ver todo")</summary>
    public const string DataTableViewAll = nameof(DataTableViewAll);

    /// <summary>"View less" (es: "Ver menos")</summary>
    public const string DataTableViewLess = nameof(DataTableViewLess);

    /// <summary>"No items to show." (es: "No hay elementos."): table without data.</summary>
    public const string DataTableEmpty = nameof(DataTableEmpty);

    /// <summary>"No results found." (es: "No se han encontrado resultados."): search or filters with no matches.</summary>
    public const string DataTableNoMatches = nameof(DataTableNoMatches);

    /// <summary>"Select all rows on this page" (es: "Seleccionar todas las filas de la página")</summary>
    public const string DataTableSelectAll = nameof(DataTableSelectAll);

    /// <summary>"Select row {0}" (es: "Seleccionar la fila {0}"): {0} = <c>ItemLabel</c> or the row number.</summary>
    public const string DataTableSelectRow = nameof(DataTableSelectRow);

    /// <summary>"{0} selected" (es: "{0} seleccionadas")</summary>
    public const string DataTableSelectedCount = nameof(DataTableSelectedCount);

    /// <summary>"Filter by {0}" (es: "Filtrar por {0}"): {0} = column title.</summary>
    public const string DataTableFilterColumn = nameof(DataTableFilterColumn);

    // Sortable (#33)

    /// <summary>"Press Space to pick up the item. Then use the arrow keys to move it, Space to drop it and Escape to cancel." (es: "Pulsa Espacio para mover el elemento. Después, usa las flechas para cambiarlo de posición, Espacio para soltarlo y Escape para cancelar."): keyboard instructions (hidden text linked with <c>aria-describedby</c>).</summary>
    public const string SortableInstructions = nameof(SortableInstructions);

    /// <summary>"sortable item" (es: "elemento ordenable"): <c>aria-roledescription</c> of each element that can be moved.</summary>
    public const string SortableRoleDescription = nameof(SortableRoleDescription);

    /// <summary>"Drag to reorder" (es: "Arrastrar para reordenar"): accessible name of the handle.</summary>
    public const string SortableHandleLabel = nameof(SortableHandleLabel);

    /// <summary>"Item" (es: "Elemento"): name of an item in the announcements when there is no <c>ItemLabel</c>.</summary>
    public const string SortableItem = nameof(SortableItem);

    /// <summary>"list {0}" (es: "lista {0}"): name of a list in the announcements when it has no <c>Label</c> ({0}: position in the group).</summary>
    public const string SortableList = nameof(SortableList);

    /// <summary>"{0} picked up. Position {1} of {2}." (es: "{0} seleccionado para mover. Posición {1} de {2}.")</summary>
    public const string SortableGrabbed = nameof(SortableGrabbed);

    /// <summary>"{0}: position {1} of {2}." (es: "{0}: posición {1} de {2}.")</summary>
    public const string SortableMoved = nameof(SortableMoved);

    /// <summary>"{0}: {1}, position {2} of {3}." (es: "{0}: {1}, posición {2} de {3}.")</summary>
    public const string SortableMovedToList = nameof(SortableMovedToList);

    /// <summary>"{0} dropped at position {1} of {2}." (es: "{0} soltado en la posición {1} de {2}.")</summary>
    public const string SortableDropped = nameof(SortableDropped);

    /// <summary>"{0} dropped in {1}, position {2} of {3}." (es: "{0} soltado en {1}, posición {2} de {3}.")</summary>
    public const string SortableDroppedInList = nameof(SortableDroppedInList);

    /// <summary>"Move cancelled: {0} returns to position {1} of {2}." (es: "Movimiento cancelado: {0} vuelve a la posición {1} de {2}.")</summary>
    public const string SortableCancelled = nameof(SortableCancelled);

    // QuickGrid (#88): texts of Phydelta.Ph4Blazor.Integrations.QuickGrid (the pager summary uses DataTableInfo and the
    // empty state, DataTableEmpty).

    /// <summary>"Column options" (es: "Opciones de columna"): button for the options of a column without a title.</summary>
    public const string QuickGridColumnOptions = nameof(QuickGridColumnOptions);

    /// <summary>"{0} column options" (es: "Opciones de la columna {0}"): {0} = column title.</summary>
    public const string QuickGridColumnOptionsFor = nameof(QuickGridColumnOptionsFor);

    // Code editor (#68): CodeMirror 6 phrases (EditorState.phrases) translated by
    // Phydelta.Ph4Blazor.Integrations.CodeEditor. "$" is the number CodeMirror inserts.

    /// <summary>"Control character" (es: "Carácter de control") (CodeMirror phrase "Control character").</summary>
    public const string CodeEditorControlCharacter = nameof(CodeEditorControlCharacter);

    /// <summary>"Selection deleted" (es: "Selección borrada") (CodeMirror phrase "Selection deleted").</summary>
    public const string CodeEditorSelectionDeleted = nameof(CodeEditorSelectionDeleted);

    /// <summary>"Folded lines" (es: "Líneas plegadas") (CodeMirror phrase "Folded lines").</summary>
    public const string CodeEditorFoldedLines = nameof(CodeEditorFoldedLines);

    /// <summary>"Unfolded lines" (es: "Líneas desplegadas") (CodeMirror phrase "Unfolded lines").</summary>
    public const string CodeEditorUnfoldedLines = nameof(CodeEditorUnfoldedLines);

    /// <summary>"to" (es: "a") (CodeMirror phrase "to").</summary>
    public const string CodeEditorTo = nameof(CodeEditorTo);

    /// <summary>"folded code" (es: "código plegado") (CodeMirror phrase "folded code").</summary>
    public const string CodeEditorFoldedCode = nameof(CodeEditorFoldedCode);

    /// <summary>"unfold" (es: "desplegar") (CodeMirror phrase "unfold").</summary>
    public const string CodeEditorUnfold = nameof(CodeEditorUnfold);

    /// <summary>"Fold line" (es: "Plegar la línea") (CodeMirror phrase "Fold line").</summary>
    public const string CodeEditorFoldLine = nameof(CodeEditorFoldLine);

    /// <summary>"Unfold line" (es: "Desplegar la línea") (CodeMirror phrase "Unfold line").</summary>
    public const string CodeEditorUnfoldLine = nameof(CodeEditorUnfoldLine);

    /// <summary>"Find" (es: "Buscar") (CodeMirror phrase "Find").</summary>
    public const string CodeEditorFind = nameof(CodeEditorFind);

    /// <summary>"Replace" (es: "Reemplazar") (CodeMirror phrase "Replace").</summary>
    public const string CodeEditorReplace = nameof(CodeEditorReplace);

    /// <summary>"next" (es: "siguiente") (CodeMirror phrase "next").</summary>
    public const string CodeEditorNext = nameof(CodeEditorNext);

    /// <summary>"previous" (es: "anterior") (CodeMirror phrase "previous").</summary>
    public const string CodeEditorPrevious = nameof(CodeEditorPrevious);

    /// <summary>"all" (es: "todos") (CodeMirror phrase "all").</summary>
    public const string CodeEditorAll = nameof(CodeEditorAll);

    /// <summary>"match case" (es: "mayúsculas y minúsculas") (CodeMirror phrase "match case").</summary>
    public const string CodeEditorMatchCase = nameof(CodeEditorMatchCase);

    /// <summary>"regexp" (es: "expresión regular") (CodeMirror phrase "regexp").</summary>
    public const string CodeEditorRegexp = nameof(CodeEditorRegexp);

    /// <summary>"by word" (es: "palabra completa") (CodeMirror phrase "by word").</summary>
    public const string CodeEditorByWord = nameof(CodeEditorByWord);

    /// <summary>"replace" (es: "reemplazar") (CodeMirror phrase "replace").</summary>
    public const string CodeEditorReplaceOne = nameof(CodeEditorReplaceOne);

    /// <summary>"replace all" (es: "reemplazar todos") (CodeMirror phrase "replace all").</summary>
    public const string CodeEditorReplaceAll = nameof(CodeEditorReplaceAll);

    /// <summary>"close" (es: "cerrar") (CodeMirror phrase "close").</summary>
    public const string CodeEditorClose = nameof(CodeEditorClose);

    /// <summary>"current match" (es: "coincidencia actual") (CodeMirror phrase "current match").</summary>
    public const string CodeEditorCurrentMatch = nameof(CodeEditorCurrentMatch);

    /// <summary>"on line" (es: "en la línea") (CodeMirror phrase "on line").</summary>
    public const string CodeEditorOnLine = nameof(CodeEditorOnLine);

    /// <summary>"replaced match on line $" (es: "coincidencia reemplazada en la línea $") (CodeMirror phrase "replaced match on line $").</summary>
    public const string CodeEditorReplacedMatchOnLine = nameof(CodeEditorReplacedMatchOnLine);

    /// <summary>"replaced $ matches" (es: "$ coincidencias reemplazadas") (CodeMirror phrase "replaced $ matches").</summary>
    public const string CodeEditorReplacedMatches = nameof(CodeEditorReplacedMatches);

    /// <summary>"Go to line" (es: "Ir a la línea") (CodeMirror phrase "Go to line").</summary>
    public const string CodeEditorGoToLine = nameof(CodeEditorGoToLine);

    /// <summary>"go" (es: "ir") (CodeMirror phrase "go").</summary>
    public const string CodeEditorGo = nameof(CodeEditorGo);

    /// <summary>"Diagnostics" (es: "Diagnósticos") (CodeMirror phrase "Diagnostics").</summary>
    public const string CodeEditorDiagnostics = nameof(CodeEditorDiagnostics);

    /// <summary>"No diagnostics" (es: "Sin diagnósticos") (CodeMirror phrase "No diagnostics").</summary>
    public const string CodeEditorNoDiagnostics = nameof(CodeEditorNoDiagnostics);

    /// <summary>"Completions" (es: "Sugerencias") (CodeMirror phrase "Completions").</summary>
    public const string CodeEditorCompletions = nameof(CodeEditorCompletions);

    // Maps (#37): texts of LeafletMap (Phydelta.Ph4Blazor.Integrations.Maps). The popup close button uses Close.

    /// <summary>"Map" (es: "Mapa"): accessible name (<c>aria-label</c>) of a map without <c>AriaLabel</c>.</summary>
    public const string MapLabel = nameof(MapLabel);

    /// <summary>"Zoom in" (es: "Acercar"): the "+" button of the zoom control.</summary>
    public const string MapZoomIn = nameof(MapZoomIn);

    /// <summary>"Zoom out" (es: "Alejar"): the "−" button of the zoom control.</summary>
    public const string MapZoomOut = nameof(MapZoomOut);

    // Calendar (#36): texts of EventCalendar (Phydelta.Ph4Blazor.Integrations.Calendar). The previous and next buttons use Previous and
    // Next; the texts inside the calendar (days, months, "all day", "+2 more"…) are set by FullCalendar in its
    // language, which comes from the same culture.

    /// <summary>"Calendar navigation" (es: "Navegación del calendario"): accessible name of the toolbar.</summary>
    public const string CalendarToolbar = nameof(CalendarToolbar);

    /// <summary>"Today" (es: "Hoy"): button that returns to today's period.</summary>
    public const string CalendarToday = nameof(CalendarToday);

    /// <summary>"Calendar views" (es: "Vistas del calendario"): accessible name of the group of views.</summary>
    public const string CalendarViews = nameof(CalendarViews);

    /// <summary>"Month" (es: "Mes").</summary>
    public const string CalendarViewMonth = nameof(CalendarViewMonth);

    /// <summary>"Week" (es: "Semana").</summary>
    public const string CalendarViewWeek = nameof(CalendarViewWeek);

    /// <summary>"Day" (es: "Día").</summary>
    public const string CalendarViewDay = nameof(CalendarViewDay);

    /// <summary>"List" (es: "Agenda"): week list.</summary>
    public const string CalendarViewList = nameof(CalendarViewList);

    /// <summary>"Month list" (es: "Agenda del mes").</summary>
    public const string CalendarViewListMonth = nameof(CalendarViewListMonth);

    /// <summary>"Year" (es: "Año"): year list.</summary>
    public const string CalendarViewListYear = nameof(CalendarViewListYear);

    /// <summary>
    /// "The interactive calendar is not available on this page." (es: "El calendario interactivo no está disponible en esta página."):
    /// fallback notice in Static SSR.
    /// </summary>
    public const string CalendarStatic = nameof(CalendarStatic);

    /// <summary>"No events." (es: "No hay eventos."): fallback in Static SSR with no events.</summary>
    public const string CalendarNoEvents = nameof(CalendarNoEvents);

    /// <summary>"All day" (es: "Todo el día"): all-day events in the fallback in Static SSR.</summary>
    public const string CalendarAllDay = nameof(CalendarAllDay);

    // Charts (#34): texts of Phydelta.Ph4Blazor.Charts.

    /// <summary>"Chart" (es: "Gráfico"): default accessible name of a chart.</summary>
    public const string ChartLabel = nameof(ChartLabel);

    /// <summary>"Loading…" (es: "Cargando…"): text of the loading indicator of a chart.</summary>
    public const string ChartLoading = nameof(ChartLoading);

    // TableOfContents (#106).

    /// <summary>"Table of contents" (es: "Índice"): default accessible name of the <c>&lt;nav&gt;</c> of a table of contents.</summary>
    public const string TableOfContentsLabel = nameof(TableOfContentsLabel);

    // CommandPalette (#105).

    /// <summary>"Command palette" (es: "Paleta de órdenes"): accessible name of the dialog, the field and the list.</summary>
    public const string CommandPaletteAriaLabel = nameof(CommandPaletteAriaLabel);

    /// <summary>"Search for a page or command…" (es: "Busca una página o una orden…"): help text of the field.</summary>
    public const string CommandPalettePlaceholder = nameof(CommandPalettePlaceholder);

    /// <summary>"Searching…" (es: "Buscando…"): while searching and there are no results yet.</summary>
    public const string CommandPaletteSearching = nameof(CommandPaletteSearching);

    /// <summary>"No results" (es: "Sin resultados").</summary>
    public const string CommandPaletteNoResults = nameof(CommandPaletteNoResults);

    /// <summary>"Recent" (es: "Recientes"): title of the recent group with an empty query.</summary>
    public const string CommandPaletteRecent = nameof(CommandPaletteRecent);

    /// <summary>"1 result" (es: "1 resultado"): hidden notice for screen readers.</summary>
    public const string CommandPaletteCountOne = nameof(CommandPaletteCountOne);

    /// <summary>"{0} results" (es: "{0} resultados"): hidden notice for screen readers.</summary>
    public const string CommandPaletteCountMany = nameof(CommandPaletteCountMany);

    /// <summary>"Open the command palette" (es: "Abrir la paleta de órdenes"): description of the shortcut in the help.</summary>
    public const string CommandPaletteHotkeyDescription = nameof(CommandPaletteHotkeyDescription);

    // LinkPreview (#107).

    /// <summary>"Loading preview…" (es: "Cargando vista previa…"): indicator of the <c>LinkPreview</c> panel with <c>ShowLoading</c>.</summary>
    public const string LinkPreviewLoading = nameof(LinkPreviewLoading);

    /// <summary>"Link preview" (es: "Vista previa del enlace"): accessible name of the <c>LinkPreview</c> panel with <c>Interactive</c>.</summary>
    public const string LinkPreviewLabel = nameof(LinkPreviewLabel);

    // ZoomPanViewer (#108).

    /// <summary>"Zoomable viewer" (es: "Visor ampliable"): default accessible name of the viewer.</summary>
    public const string ZoomPanViewerLabel = nameof(ZoomPanViewerLabel);

    /// <summary>"Viewer controls" (es: "Controles del visor"): accessible name of the button bar.</summary>
    public const string ZoomPanViewerToolbar = nameof(ZoomPanViewerToolbar);

    /// <summary>"Zoom in" (es: "Ampliar").</summary>
    public const string ZoomPanViewerZoomIn = nameof(ZoomPanViewerZoomIn);

    /// <summary>"Zoom out" (es: "Reducir").</summary>
    public const string ZoomPanViewerZoomOut = nameof(ZoomPanViewerZoomOut);

    /// <summary>"Fit to view" (es: "Ajustar a la vista").</summary>
    public const string ZoomPanViewerFit = nameof(ZoomPanViewerFit);

    /// <summary>"Actual size" (es: "Tamaño real").</summary>
    public const string ZoomPanViewerActualSize = nameof(ZoomPanViewerActualSize);

    /// <summary>"Full screen" (es: "Pantalla completa") (button with <c>aria-pressed</c>).</summary>
    public const string ZoomPanViewerFullscreen = nameof(ZoomPanViewerFullscreen);

    /// <summary>Hidden help of the viewer with the keys (<c>aria-describedby</c>).</summary>
    public const string ZoomPanViewerHint = nameof(ZoomPanViewerHint);

    // MermaidDiagram (#126, Phydelta.Ph4Blazor.Integrations.Diagrams).

    /// <summary>"Diagram" (es: "Diagrama"): default accessible name of a <c>MermaidDiagram</c> without a title.</summary>
    public const string MermaidDiagramLabel = nameof(MermaidDiagramLabel);

    /// <summary>"Diagram error" (es: "Error en el diagrama"): title of the syntax error.</summary>
    public const string MermaidDiagramError = nameof(MermaidDiagramError);

    /// <summary>"Diagram error (line {0})" (es: "Error en el diagrama (línea {0})"): title of the error with the line.</summary>
    public const string MermaidDiagramErrorLine = nameof(MermaidDiagramErrorLine);

    /// <summary>"Diagram actions" (es: "Acciones del diagrama"): accessible name of the bar.</summary>
    public const string MermaidDiagramToolbar = nameof(MermaidDiagramToolbar);

    /// <summary>"Copy code" (es: "Copiar código").</summary>
    public const string MermaidDiagramCopy = nameof(MermaidDiagramCopy);

    /// <summary>"Code copied" (es: "Código copiado"): the copy button after copying.</summary>
    public const string MermaidDiagramCopied = nameof(MermaidDiagramCopied);

    /// <summary>"Download SVG" (es: "Descargar SVG").</summary>
    public const string MermaidDiagramDownloadSvg = nameof(MermaidDiagramDownloadSvg);

    /// <summary>"Download PNG" (es: "Descargar PNG").</summary>
    public const string MermaidDiagramDownloadPng = nameof(MermaidDiagramDownloadPng);

    // Kanban (#42).

    /// <summary>"Board" (es: "Tablero"): default accessible name of a <c>Kanban</c>.</summary>
    public const string KanbanLabel = nameof(KanbanLabel);

    /// <summary>"Cards: {0}" (es: "Tarjetas: {0}"): hidden text of the count of a column.</summary>
    public const string KanbanColumnCount = nameof(KanbanColumnCount);


    // Chat (#42).

    /// <summary>"Conversations" (es: "Conversaciones"): name of a <c>ChatConversationList</c>.</summary>
    public const string ChatConversations = nameof(ChatConversations);

    /// <summary>"Messages" (es: "Mensajes"): name of a <c>ChatThread</c>.</summary>
    public const string ChatMessages = nameof(ChatMessages);

    /// <summary>"Unread messages: {0}" (es: "Mensajes sin leer: {0}"): hidden text of the unread count of a <c>ChatConversation</c>.</summary>
    public const string ChatUnread = nameof(ChatUnread);

    /// <summary>"Message" (es: "Mensaje"): name of the field of a <c>ChatComposer</c>.</summary>
    public const string ChatComposerLabel = nameof(ChatComposerLabel);

    /// <summary>"Write a message…" (es: "Escribe un mensaje…"): placeholder of the field of a <c>ChatComposer</c>.</summary>
    public const string ChatComposerPlaceholder = nameof(ChatComposerPlaceholder);

    /// <summary>"Send" (es: "Enviar"): send button of a <c>ChatComposer</c>.</summary>
    public const string ChatSend = nameof(ChatSend);

    /// <summary>"Insert emoji" (es: "Insertar emoji"): button and panel of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerLabel = nameof(EmojiPickerLabel);

    /// <summary>"Smileys" (es: "Caras"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerSmileys = nameof(EmojiPickerSmileys);

    /// <summary>"People and gestures" (es: "Personas y gestos"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerGestures = nameof(EmojiPickerGestures);

    /// <summary>"Animals and nature" (es: "Animales y naturaleza"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerAnimals = nameof(EmojiPickerAnimals);

    /// <summary>"Food and drink" (es: "Comida y bebida"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerFood = nameof(EmojiPickerFood);

    /// <summary>"Activities" (es: "Actividades"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerActivities = nameof(EmojiPickerActivities);

    /// <summary>"Travel and places" (es: "Viajes y lugares"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerTravel = nameof(EmojiPickerTravel);

    /// <summary>"Objects" (es: "Objetos"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerObjects = nameof(EmojiPickerObjects);

    /// <summary>"Symbols" (es: "Símbolos"): category of an <c>EmojiPicker</c>.</summary>
    public const string EmojiPickerSymbols = nameof(EmojiPickerSymbols);


    // Email (#42).

    /// <summary>"Messages" (es: "Mensajes"): name of the list of an <c>EmailList</c>.</summary>
    public const string EmailListLabel = nameof(EmailListLabel);

    /// <summary>"No messages" (es: "No hay mensajes"): <c>EmailList</c> without messages.</summary>
    public const string EmailEmpty = nameof(EmailEmpty);

    /// <summary>"Select all" (es: "Seleccionar todos"): check box of the toolbar of an <c>EmailList</c>.</summary>
    public const string EmailSelectAll = nameof(EmailSelectAll);

    /// <summary>"Select the message from {0}: {1}" (es: "Seleccionar el mensaje de {0}: {1}"): check box of a row ({0} sender, {1} subject).</summary>
    public const string EmailSelect = nameof(EmailSelect);

    /// <summary>"Starred" (es: "Destacado"): star button (with <c>aria-pressed</c>).</summary>
    public const string EmailStar = nameof(EmailStar);

    /// <summary>"Unread:" (es: "No leído:"): hidden text before the subject of an unread message.</summary>
    public const string EmailUnread = nameof(EmailUnread);

    /// <summary>"Attachments" (es: "Adjuntos"): attachment mark and title of the attachments of an <c>EmailView</c>.</summary>
    public const string EmailAttachments = nameof(EmailAttachments);

    /// <summary>"To:" (es: "Para:"): before the recipients of an <c>EmailView</c>.</summary>
    public const string EmailTo = nameof(EmailTo);


    // FileManager (#42).

    /// <summary>"Files" (es: "Archivos"): default accessible name of a <c>FileManager</c>.</summary>
    public const string FileManagerLabel = nameof(FileManagerLabel);

    /// <summary>"View" (es: "Vista"): group of view buttons.</summary>
    public const string FileManagerViewLabel = nameof(FileManagerViewLabel);

    /// <summary>"Grid view" (es: "Vista de cuadrícula"): tiles button.</summary>
    public const string FileManagerGridView = nameof(FileManagerGridView);

    /// <summary>"List view" (es: "Vista de lista"): list button.</summary>
    public const string FileManagerListView = nameof(FileManagerListView);

    /// <summary>"Name" (es: "Nombre"): header of the list.</summary>
    public const string FileManagerName = nameof(FileManagerName);

    /// <summary>"Size" (es: "Tamaño"): header of the list.</summary>
    public const string FileManagerSize = nameof(FileManagerSize);

    /// <summary>"Modified" (es: "Modificado"): header of the list.</summary>
    public const string FileManagerModified = nameof(FileManagerModified);

    /// <summary>"Folder" (es: "Carpeta"): detail of a folder in the tiles.</summary>
    public const string FileManagerFolder = nameof(FileManagerFolder);

    /// <summary>"This folder is empty" (es: "Esta carpeta está vacía"): <c>FileManager</c> without items.</summary>
    public const string FileManagerEmpty = nameof(FileManagerEmpty);

    /// <summary>"Select {0}" (es: "Seleccionar {0}"): check box of an item ({0} name).</summary>
    public const string FileManagerSelect = nameof(FileManagerSelect);

    /// <summary>"Select all" (es: "Seleccionar todo"): check box of the header of the list.</summary>
    public const string FileManagerSelectAll = nameof(FileManagerSelectAll);

    // GanttChart (#152, Phydelta.Ph4Blazor.Integrations.Gantt).

    /// <summary>"Gantt chart" (es: "Diagrama de Gantt"): default accessible name of a <c>GanttChart</c>.</summary>
    public const string GanttChartLabel = nameof(GanttChartLabel);

    /// <summary>"Gantt chart tools" (es: "Herramientas del diagrama de Gantt"): accessible name of the toolbar.</summary>
    public const string GanttToolbar = nameof(GanttToolbar);

    /// <summary>"Today" (es: "Hoy"): button that scrolls the timeline to today.</summary>
    public const string GanttToday = nameof(GanttToday);

    /// <summary>"Time scale" (es: "Escala de tiempo"): accessible name of the group of scales.</summary>
    public const string GanttScales = nameof(GanttScales);

    /// <summary>"Days" (es: "Días"): day scale.</summary>
    public const string GanttScaleDay = nameof(GanttScaleDay);

    /// <summary>"Weeks" (es: "Semanas"): week scale.</summary>
    public const string GanttScaleWeek = nameof(GanttScaleWeek);

    /// <summary>"Months" (es: "Meses"): month scale.</summary>
    public const string GanttScaleMonth = nameof(GanttScaleMonth);

    /// <summary>"Quarters" (es: "Trimestres"): quarter scale.</summary>
    public const string GanttScaleQuarter = nameof(GanttScaleQuarter);

    /// <summary>"Years" (es: "Años"): year scale.</summary>
    public const string GanttScaleYear = nameof(GanttScaleYear);

    /// <summary>"Task" (es: "Tarea"): header of the column of names.</summary>
    public const string GanttTaskName = nameof(GanttTaskName);

    /// <summary>"Start" (es: "Inicio"): header of the column of start dates.</summary>
    public const string GanttStart = nameof(GanttStart);

    /// <summary>"End" (es: "Fin"): header of the column of end dates (Static SSR table).</summary>
    public const string GanttEnd = nameof(GanttEnd);

    /// <summary>"Duration" (es: "Duración"): header of the column of durations.</summary>
    public const string GanttDuration = nameof(GanttDuration);

    /// <summary>"Progress" (es: "Progreso"): header of the column of progress (Static SSR table).</summary>
    public const string GanttProgress = nameof(GanttProgress);

    /// <summary>"The interactive chart needs JavaScript. These are its tasks:" (es: "El diagrama interactivo necesita JavaScript. Estas son sus tareas:"): notice without interactivity (Static SSR).</summary>
    public const string GanttStatic = nameof(GanttStatic);

    /// <summary>"No tasks" (es: "Sin tareas"): table without tasks (Static SSR).</summary>
    public const string GanttNoTasks = nameof(GanttNoTasks);
}
