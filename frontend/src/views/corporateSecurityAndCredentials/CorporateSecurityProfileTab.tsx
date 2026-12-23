import React from 'react';
import {
  VortexBlockShell,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  UserProfilePreferenceDto,
  UpdateUserProfilePreferenceRequest,
} from '../../types/modular-engine';
import { CheckCircle2 } from 'lucide-react';

export interface CorporateSecurityProfileTabProps {
  profile: UserProfilePreferenceDto | null;
  profileForm: UpdateUserProfilePreferenceRequest;
  setProfileForm: React.Dispatch<React.SetStateAction<UpdateUserProfilePreferenceRequest>>;
  profileSuccessMessage: string;
  handleUpdateProfile: (e: React.FormEvent) => Promise<void>;
}

export const CorporateSecurityProfileTab: React.FC<CorporateSecurityProfileTabProps> = ({
  profile,
  profileForm,
  setProfileForm,
  profileSuccessMessage,
  handleUpdateProfile,
}) => {
  const { t } = useVortexI18n();
  if (!profile) return null;

  return (
    <form onSubmit={handleUpdateProfile} className="space-y-6">
      {profileSuccessMessage && (
        <div className="flex items-center gap-2 rounded-lg bg-[var(--vtx-semanticOkBg)] p-3 text-sm text-[var(--vtx-semanticOkText)]">
          <CheckCircle2 className="h-5 w-5" />
          <span>{profileSuccessMessage}</span>
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <VortexBlockShell
          title={t('Información Personal y Contacto')}
          subtitle={t('Datos de contacto corporativo e identidad operativa en el ERP.')}
        >
          <div className="space-y-4">
            <VortexInput
              label={t('Nombre Completo')}
              required
              value={profileForm.fullName}
              onChange={(val) => setProfileForm({ ...profileForm, fullName: val })}
            />

            <VortexInput
              label="Correo Electrónico Corporativo"
              type="email"
              required
              value={profileForm.email}
              onChange={(val) => setProfileForm({ ...profileForm, email: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Teléfono Fijo"
                value={profileForm.phoneNumber}
                onChange={(val) => setProfileForm({ ...profileForm, phoneNumber: val })}
              />
              <VortexInput
                label="Extensión"
                value={profileForm.extension}
                onChange={(val) => setProfileForm({ ...profileForm, extension: val })}
              />
            </div>

            <VortexInput
              label="Teléfono Móvil / Celular"
              value={profileForm.mobileNumber}
              onChange={(val) => setProfileForm({ ...profileForm, mobileNumber: val })}
            />
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          title="Ubicación y Límites Financieros"
          subtitle={t('Base operativa asignada, facultades de compra y aprobaciones.')}
        >
          <div className="space-y-4">
            <VortexInput
              label="Puesto / Cargo"
              value={profileForm.jobTitle}
              onChange={(val) => setProfileForm({ ...profileForm, jobTitle: val })}
            />

            <VortexSelect
              label="Base / Terminal Asignada"
              value={profileForm.baseLocation}
              onChange={(val) => setProfileForm({ ...profileForm, baseLocation: val })}
              options={[
                { value: 'TERMINAL_MATRIZ_CDMX', label: 'Terminal Matriz Ciudad de México' },
                { value: 'BASE_NORTE_MONTERREY', label: 'Base Operativa y Taller Monterrey' },
                { value: 'TERMINAL_NUEVO_LAREDO', label: 'Terminal Fronteriza Nuevo Laredo' },
                { value: 'HUB_GUADALAJARA', label: 'Terminal Hub Guadalajara' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Monto Mín. Compras ($)"
                type="number"
                value={profileForm.minPurchaseApprovalLimit.toString()}
                onChange={(val) => setProfileForm({ ...profileForm, minPurchaseApprovalLimit: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Monto Máx. Compras ($)"
                type="number"
                value={profileForm.maxPurchaseApprovalLimit.toString()}
                onChange={(val) => setProfileForm({ ...profileForm, maxPurchaseApprovalLimit: parseFloat(val) || 0 })}
              />
            </div>

            <VortexTextarea
              label="Observaciones Operativas"
              rows={2}
              value={profileForm.observations}
              onChange={(val) => setProfileForm({ ...profileForm, observations: val })}
            />
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          title="Personalización Visual Nórdica"
          subtitle="Paleta de diseño VTX-SYS-06, zona horaria y canales de notificación."
        >
          <div className="space-y-4">
            <VortexSelect
              label="Paleta Oficial Vortex"
              value={profileForm.themePalette}
              onChange={(val) => setProfileForm({ ...profileForm, themePalette: val })}
              options={[
                { value: 'VTX-SYS-06-GLACIER', label: 'Nordic Glacier (Modo Claro Oficial)' },
                { value: 'VTX-SYS-06-GRAPHITE', label: 'Nordic Graphite Executive (Modo Oscuro Oficial)' },
              ]}
            />

            <VortexSelect
              label="Esquema de Semáforo de Estatus"
              value={profileForm.statusColorPreset}
              onChange={(val) => setProfileForm({ ...profileForm, statusColorPreset: val })}
              options={[
                { value: 'ESTANDAR', label: 'Estándar Nórdico (Verde / Amarillo / Rojo / Azul)' },
                { value: 'ALTO_CONTRASTE', label: 'Alto Contraste para Patios Operativos' },
                { value: 'SEMAFORO_OPERATIVO', label: 'Semáforo Estricto de Tráfico' },
              ]}
            />

            <VortexSelect
              label="Zona Horaria"
              value={profileForm.timeZoneId}
              onChange={(val) => setProfileForm({ ...profileForm, timeZoneId: val })}
              options={[
                { value: 'America/Mexico_City', label: 'Centro de México (GMT-6)' },
                { value: 'America/Monterrey', label: 'Monterrey / Noreste (GMT-6)' },
                { value: 'America/Tijuana', label: 'Pacífico / Tijuana (GMT-8)' },
                { value: 'America/Matamoros', label: 'Frontera Norte (GMT-6)' },
              ]}
            />

            <div className="flex flex-col gap-2 pt-2">
              <VortexCheckbox
                label="Recibir notificaciones y alertas por correo"
                checked={profileForm.notifyEmail}
                onChange={(checked) => setProfileForm({ ...profileForm, notifyEmail: checked })}
              />
              <VortexCheckbox
                label="Recibir avisos de pánico / urgencia por SMS"
                checked={profileForm.notifySms}
                onChange={(checked) => setProfileForm({ ...profileForm, notifySms: checked })}
              />
            </div>
          </div>
        </VortexBlockShell>
      </div>

      <div className="flex justify-end gap-3">
        <VortexButton
          type="submit"
          variant="primary"
          icon={CheckCircle2}
        >
          Guardar Cambios de Perfil
        </VortexButton>
      </div>
    </form>
  );
};
