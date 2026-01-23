using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using ShoppingCart.Entities.Models;

public class EmailSender : IEmailSender
{
	private readonly EmailSettings _settings;

	public EmailSender(IOptions<EmailSettings> settings)
	{
		_settings = settings.Value;
	}

	public async Task SendEmailAsync(string email, string subject, string htmlMessage)
	{
		var message = new MimeMessage();
		message.From.Add(MailboxAddress.Parse(_settings.Username));
		message.To.Add(MailboxAddress.Parse(email));
		message.Subject = subject;

		message.Body = new TextPart("html")
		{
			Text = htmlMessage
		};

		using var client = new SmtpClient();

		await client.ConnectAsync(
			_settings.SmtpServer,
			_settings.SmtpPort,
			SecureSocketOptions.StartTls
		);

		await client.AuthenticateAsync(
			_settings.Username,
			_settings.Password
		);

		await client.SendAsync(message);
		await client.DisconnectAsync(true);
	}
}
