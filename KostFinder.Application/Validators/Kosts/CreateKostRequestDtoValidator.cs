using System.Text.RegularExpressions;
using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.Validators.Kosts;

public partial class CreateKostRequestDtoValidator : AbstractValidator<CreateKostRequestDto>
{
    [GeneratedRegex("^62[1-9][0-9]{7,12}$", RegexOptions.CultureInvariant)]
    private static partial Regex NormalizedIndonesianPhoneRegex();

    public CreateKostRequestDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kost name is required.")
            .MaximumLength(255).WithMessage("Kost name must not exceed 255 characters.");

        RuleFor(x => x.Description)
            .NotNull().WithMessage("Description cannot be null.")
            .MaximumLength(3000).WithMessage("Description must not exceed 3000 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Kost type is invalid.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(500).WithMessage("Address must not exceed 500 characters.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m).WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m).WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.GmapsUrl)
            .NotNull().WithMessage("Google Maps URL cannot be null.")
            .MaximumLength(500).WithMessage("Google Maps URL must not exceed 500 characters.")
            .Must(BeValidHttpUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.GmapsUrl))
            .WithMessage("Google Maps URL must be a valid HTTP or HTTPS URL.");

        RuleFor(x => x.BasePriceMonthly)
            .GreaterThan(0m).WithMessage("Base monthly price must be greater than zero.");

        RuleFor(x => x.ContactName)
            .NotNull().WithMessage("Contact name cannot be null.")
            .MaximumLength(150).WithMessage("Contact name must not exceed 150 characters.");

        RuleFor(x => x.ContactNumber)
            .NotEmpty().WithMessage("Contact number is required.")
            .MaximumLength(30).WithMessage("Contact number must not exceed 30 characters.")
            .Must(BeValidIndonesianWhatsAppNumber)
            .WithMessage("Contact number must be a valid Indonesian phone or WhatsApp number.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Publication status is invalid.")
            .Must(status => status is PublicationStatus.Draft or PublicationStatus.Published)
            .WithMessage("Initial publication status must be Draft or Published.");

        RuleFor(x => x.FacilityIds)
            .NotNull().WithMessage("FacilityIds cannot be null.");

        RuleForEach(x => x.FacilityIds)
            .GreaterThan(0).WithMessage("Each facility ID must be greater than zero.");

        RuleFor(x => x.Images)
            .NotNull().WithMessage("Images cannot be null.");

        RuleForEach(x => x.Images)
            .SetValidator(new CreateKostImageDtoValidator());
    }

    private static bool BeValidHttpUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return true;
        }

        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    private static bool BeValidIndonesianWhatsAppNumber(string? rawPhoneNumber)
    {
        if (string.IsNullOrWhiteSpace(rawPhoneNumber))
        {
            return false;
        }

        var normalized = PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(rawPhoneNumber);
        return normalized.Length <= 30 && NormalizedIndonesianPhoneRegex().IsMatch(normalized);
    }
}
