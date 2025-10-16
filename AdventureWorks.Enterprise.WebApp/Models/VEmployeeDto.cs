namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa los datos de un empleado en la vista de empleados.
    /// </summary>
    public class VEmployeeDto
    {
        /// <summary>
        /// Identificador de la entidad de negocio del empleado.
        /// </summary>
        public int? BusinessEntityId { get; set; }

        /// <summary>
        /// Título del empleado (por ejemplo, Sr., Sra., Dr.).
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Nombre del empleado.
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Segundo nombre del empleado.
        /// </summary>
        public string? MiddleName { get; set; }

        /// <summary>
        /// Apellido del empleado.
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Sufijo del nombre del empleado (por ejemplo, Jr., III).
        /// </summary>
        public string? Suffix { get; set; }

        /// <summary>
        /// Cargo o puesto de trabajo del empleado.
        /// </summary>
        public string? JobTitle { get; set; }

        /// <summary>
        /// Número de teléfono del empleado.
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Tipo de número de teléfono (por ejemplo, móvil, oficina).
        /// </summary>
        public string? PhoneNumberType { get; set; }

        /// <summary>
        /// Dirección de correo electrónico del empleado.
        /// </summary>
        public string? EmailAddress { get; set; }

        /// <summary>
        /// Nivel de promoción por correo electrónico.
        /// </summary>
        public int? EmailPromotion { get; set; }

        /// <summary>
        /// Primera línea de la dirección del empleado.
        /// </summary>
        public string? AddressLine1 { get; set; }

        /// <summary>
        /// Segunda línea de la dirección del empleado.
        /// </summary>
        public string? AddressLine2 { get; set; }

        /// <summary>
        /// Ciudad de residencia del empleado.
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Nombre de la provincia o estado.
        /// </summary>
        public string? StateProvinceName { get; set; }

        /// <summary>
        /// Código postal de la dirección del empleado.
        /// </summary>
        public string? PostalCode { get; set; }

        /// <summary>
        /// Nombre del país o región.
        /// </summary>
        public string? CountryRegionName { get; set; }

        /// <summary>
        /// Información de contacto adicional del empleado.
        /// </summary>
        public string? AdditionalContactInfo { get; set; }
    }
}
