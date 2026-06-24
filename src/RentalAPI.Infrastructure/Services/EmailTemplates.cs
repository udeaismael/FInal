namespace RentalAPI.Infrastructure.Services;

public static class EmailTemplates
{
    private const string BaseStyle = @"
        font-family:'Segoe UI',system-ui,sans-serif;
        background:#F8FAFC;
        padding:0;margin:0;
    ";

    private static string Wrap(string content) => $@"
<!DOCTYPE html><html><head><meta charset='utf-8'></head>
<body style='{BaseStyle}'>
<table width='100%' cellpadding='0' cellspacing='0' style='background:#F8FAFC;padding:32px 0'>
  <tr><td align='center'>
    <table width='600' cellpadding='0' cellspacing='0' style='background:#fff;border-radius:12px;overflow:hidden;border:1px solid #CBD5E1;'>
      <tr>
        <td style='background:linear-gradient(135deg,#4F46E5,#7C3AED);padding:32px 40px;'>
          <h1 style='color:#fff;margin:0;font-size:24px;font-weight:700;'>🏠 RentaKey</h1>
          <p style='color:#e0e0ff;margin:4px 0 0;font-size:14px;'>Propiedades verificadas · Reservas seguras</p>
        </td>
      </tr>
      <tr>
        <td style='padding:40px;color:#0F172A;'>
          {content}
        </td>
      </tr>
      <tr>
        <td style='background:#F1F5F9;padding:20px 40px;text-align:center;'>
          <p style='color:#64748B;font-size:12px;margin:0;'>© {DateTime.Now.Year} RentaKey · Medellín, Colombia</p>
        </td>
      </tr>
    </table>
  </td></tr>
</table>
</body></html>";

    public static string WelcomeClient(string firstName) => Wrap($@"
        <h2 style='color:#4F46E5;margin-top:0;'>¡Bienvenido a RentaKey, {firstName}! 🎉</h2>
        <p style='color:#334155;font-size:15px;line-height:1.6;'>
            Estamos emocionados de tenerte como parte de nuestra comunidad. Con RentaKey puedes explorar
            propiedades verificadas, hacer reservas seguras y vivir experiencias increíbles.
        </p>
        <div style='background:#F1F5F9;border-radius:8px;padding:20px;margin:24px 0;'>
          <h4 style='color:#4F46E5;margin-top:0;'>¿Qué puedes hacer?</h4>
          <ul style='color:#334155;padding-left:20px;line-height:1.8;'>
            <li>🔍 Buscar propiedades por ciudad y fechas</li>
            <li>❤️ Guardar tus favoritas en tu wishlist</li>
            <li>📅 Reservar con confirmación inmediata</li>
            <li>🆔 Verificar tu identidad con KYC seguro</li>
          </ul>
        </div>
        <a href='http://localhost:8081' style='display:inline-block;background:linear-gradient(135deg,#4F46E5,#7C3AED);color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:600;font-size:15px;'>
            Explorar propiedades →
        </a>
    ");

    public static string WelcomeOwner(string firstName) => Wrap($@"
        <h2 style='color:#EC4899;margin-top:0;'>¡Bienvenido, propietario {firstName}! 🏠</h2>
        <p style='color:#334155;font-size:15px;line-height:1.6;'>
            Tu cuenta de propietario en RentaKey ha sido creada exitosamente. Ahora puedes
            publicar tus propiedades y comenzar a recibir reservas verificadas.
        </p>
        <div style='background:#FDF2F8;border-radius:8px;padding:20px;margin:24px 0;border-left:4px solid #EC4899;'>
          <h4 style='color:#EC4899;margin-top:0;'>Como propietario puedes:</h4>
          <ul style='color:#334155;padding-left:20px;line-height:1.8;'>
            <li>➕ Publicar propiedades con fotos</li>
            <li>📊 Ver el dashboard con métricas</li>
            <li>📩 Recibir notificaciones de reservas</li>
            <li>✏️ Editar o eliminar tus publicaciones</li>
          </ul>
        </div>
        <a href='http://localhost:8081/OwnerProperties' style='display:inline-block;background:linear-gradient(135deg,#EC4899,#7C3AED);color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:600;font-size:15px;'>
            Ir al Panel Propietario →
        </a>
    ");

    public static string ReservationConfirmedClient(string firstName, string propertyTitle, string city, DateTime checkIn, DateTime checkOut, decimal total) => Wrap($@"
        <h2 style='color:#10B981;margin-top:0;'>✅ Reserva confirmada</h2>
        <p style='color:#334155;'>Hola <strong>{firstName}</strong>, tu reserva ha sido confirmada exitosamente.</p>
        <div style='background:#F0FDF4;border-radius:8px;padding:24px;margin:20px 0;border-left:4px solid #10B981;'>
          <h3 style='color:#0F172A;margin-top:0;'>{propertyTitle}</h3>
          <p style='color:#334155;margin:4px 0;'>📍 {city}</p>
          <hr style='border:1px solid #D1FAE5;margin:12px 0;'>
          <div style='display:grid;gap:8px;'>
            <p style='margin:4px 0;'><strong>📅 Check-in:</strong> {checkIn:dd/MM/yyyy} a las 14:00</p>
            <p style='margin:4px 0;'><strong>📅 Check-out:</strong> {checkOut:dd/MM/yyyy} a las 12:00</p>
            <p style='margin:4px 0;'><strong>💰 Total:</strong> <span style='color:#10B981;font-size:18px;font-weight:700;'>${total:N0} COP</span></p>
          </div>
        </div>
        <p style='color:#64748B;font-size:13px;'>Si necesitas cancelar, puedes hacerlo desde tu panel de reservas.</p>
    ");

    public static string ReservationNotifyOwner(string ownerName, string clientName, string clientEmail, string propertyTitle, DateTime checkIn, DateTime checkOut, decimal total) => Wrap($@"
        <h2 style='color:#4F46E5;margin-top:0;'>🔔 Nueva reserva recibida</h2>
        <p style='color:#334155;'>Hola <strong>{ownerName}</strong>, tienes una nueva reserva para tu propiedad.</p>
        <div style='background:#EEF2FF;border-radius:8px;padding:24px;margin:20px 0;border-left:4px solid #4F46E5;'>
          <h3 style='color:#0F172A;margin-top:0;'>{propertyTitle}</h3>
          <hr style='border:1px solid #C7D2FE;margin:12px 0;'>
          <p style='margin:6px 0;'><strong>👤 Cliente:</strong> {clientName} ({clientEmail})</p>
          <p style='margin:6px 0;'><strong>📅 Check-in:</strong> {checkIn:dd/MM/yyyy} 14:00</p>
          <p style='margin:6px 0;'><strong>📅 Check-out:</strong> {checkOut:dd/MM/yyyy} 12:00</p>
          <p style='margin:6px 0;'><strong>💰 Total:</strong> <span style='color:#4F46E5;font-size:18px;font-weight:700;'>${total:N0} COP</span></p>
        </div>
    ");

    public static string ReservationCancelledClient(string firstName, string propertyTitle, DateTime checkIn) => Wrap($@"
        <h2 style='color:#EF4444;margin-top:0;'>❌ Reserva cancelada</h2>
        <p style='color:#334155;'>Hola <strong>{firstName}</strong>, tu reserva ha sido cancelada.</p>
        <div style='background:#FEF2F2;border-radius:8px;padding:24px;margin:20px 0;border-left:4px solid #EF4444;'>
          <h3 style='color:#0F172A;margin-top:0;'>{propertyTitle}</h3>
          <p style='margin:4px 0;'><strong>📅 Check-in original:</strong> {checkIn:dd/MM/yyyy}</p>
        </div>
        <p style='color:#334155;'>Puedes hacer una nueva reserva cuando quieras desde nuestra plataforma.</p>
        <a href='http://localhost:8081/Properties' style='display:inline-block;background:linear-gradient(135deg,#4F46E5,#7C3AED);color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:600;'>
            Explorar propiedades →
        </a>
    ");

    public static string ReservationCancelledOwner(string ownerName, string clientName, string propertyTitle, DateTime checkIn) => Wrap($@"
        <h2 style='color:#F59E0B;margin-top:0;'>⚠️ Reserva cancelada por el cliente</h2>
        <p style='color:#334155;'>Hola <strong>{ownerName}</strong>, un cliente ha cancelado una reserva.</p>
        <div style='background:#FFFBEB;border-radius:8px;padding:24px;margin:20px 0;border-left:4px solid #F59E0B;'>
          <h3 style='color:#0F172A;margin-top:0;'>{propertyTitle}</h3>
          <p style='margin:4px 0;'><strong>👤 Cliente:</strong> {clientName}</p>
          <p style='margin:4px 0;'><strong>📅 Check-in cancelado:</strong> {checkIn:dd/MM/yyyy}</p>
        </div>
        <p style='color:#64748B;font-size:13px;'>Las fechas ahora están disponibles nuevamente para reservas.</p>
    ");
    public static string ReservationCancelledByOwner(
        string clientName, string propertyTitle, string city,
        DateTime checkIn, DateTime checkOut, string ownerName) => Wrap($@"
        <h2 style='color:#F59E0B;margin-top:0;'>⚠️ Tu reserva fue cancelada por el propietario</h2>
        <p style='color:#334155;'>Hola <strong>{clientName}</strong>, lamentamos informarte que el propietario ha cancelado tu reserva.</p>
        <div style='background:#FFFBEB;border-radius:8px;padding:24px;margin:20px 0;border-left:4px solid #F59E0B;'>
          <h3 style='color:#0F172A;margin-top:0;'>{propertyTitle}</h3>
          <p style='margin:4px 0;'>📍 {city}</p>
          <hr style='border:1px solid #FDE68A;margin:12px 0;'>
          <p style='margin:4px 0;'><strong>📅 Check-in:</strong> {checkIn:dd/MM/yyyy} 14:00</p>
          <p style='margin:4px 0;'><strong>📅 Check-out:</strong> {checkOut:dd/MM/yyyy} 12:00</p>
        </div>
        <p style='color:#334155;'>El propietario <strong>{ownerName}</strong> ha desactivado esta propiedad.
           Puedes buscar alternativas en RentaKey.</p>
        <a href='http://localhost:8081/Properties' style='display:inline-block;background:linear-gradient(135deg,#4F46E5,#7C3AED);color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:600;'>
            Buscar otras propiedades →
        </a>
    ");

}
