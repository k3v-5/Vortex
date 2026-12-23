import React from 'react';
import {
  VortexButton,
  VortexCheckbox,
  VortexFileInput,
  VortexInput,
  VortexSelect,
  VortexStatusBadge,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import type {
  CompanyProvisioningResult,
  ProvisionCompanyPayload,
  ValidateCompanyCsdResult,
} from '../../types/modular-engine';

export interface StepFormProps {
  form: ProvisionCompanyPayload;
  onChange: (patch: Partial<ProvisionCompanyPayload>) => void;
}

export const Step1FiscalIdentity: React.FC<StepFormProps> = ({ form, onChange }) => (
  <div className="space-y-3 text-xs">
    <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
      <VortexInput
        label="Razón Social Oficial"
        size="sm"
        required
        placeholder="ej. Vortex Logística del Golfo S.A. de C.V."
        value={form.businessName}
        onChange={(v) => onChange({ businessName: v })}
      />
      <VortexInput
        label="Nombre Comercial"
        size="sm"
        required
        placeholder="ej. Vortex Golfo"
        value={form.tradeName}
        onChange={(v) => onChange({ tradeName: v })}
      />
    </div>
    <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
      <VortexInput
        label="RFC SAT"
        size="sm"
        required
        placeholder="VLG240101ABC"
        value={form.rfc}
        onChange={(v) => onChange({ rfc: v.toUpperCase() })}
      />
      <VortexInput
        label="Código Interno"
        size="sm"
        required
        placeholder="EMP-04"
        value={form.companyCode}
        onChange={(v) => onChange({ companyCode: v.toUpperCase() })}
      />
      <VortexSelect
        label="Entorno de Empresa"
        size="sm"
        value={form.environmentType}
        onChange={(v) => onChange({ environmentType: v, isDemo: v === 'Demo' })}
        options={[
          { value: 'Production', label: 'Producción (Real)' },
          { value: 'Sandbox', label: 'Sandbox (Pruebas)' },
          { value: 'Demo', label: 'Demo' },
        ]}
      />
    </div>
    <div className="grid grid-cols-1 md:grid-cols-4 gap-3">
      <VortexInput
        label="Régimen SAT"
        size="sm"
        required
        value={form.taxRegime}
        onChange={(v) => onChange({ taxRegime: v })}
      />
      <VortexInput
        label="Código Postal"
        size="sm"
        value={form.postalCode}
        onChange={(v) => onChange({ postalCode: v })}
      />
      <VortexInput
        label="Serie Factura"
        size="sm"
        value={form.invoiceSeries}
        onChange={(v) => onChange({ invoiceSeries: v.toUpperCase() })}
      />
      <VortexInput
        label="Serie Carta Porte"
        size="sm"
        value={form.cartaPorteSeries}
        onChange={(v) => onChange({ cartaPorteSeries: v.toUpperCase() })}
      />
    </div>
    <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
      <VortexInput
        label="Calle Fiscal"
        size="sm"
        value={form.fiscalStreet}
        onChange={(v) => onChange({ fiscalStreet: v })}
      />
      <VortexInput
        label="Número Ext."
        size="sm"
        value={form.exteriorNumber}
        onChange={(v) => onChange({ exteriorNumber: v })}
      />
      <VortexInput
        label="Municipio / Estado"
        size="sm"
        value={form.municipality}
        onChange={(v) => onChange({ municipality: v, state: v })}
      />
    </div>
    <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
      <VortexInput
        label="Correo de Facturación"
        size="sm"
        value={form.primaryContactEmail}
        onChange={(v) => onChange({ primaryContactEmail: v })}
      />
      <VortexInput
        label="Permiso General SCT"
        size="sm"
        value={form.sctGeneralPermitNumber || ''}
        onChange={(v) => onChange({ sctGeneralPermitNumber: v })}
      />
    </div>
  </div>
);

export interface Step2CsdProps {
  cerFile: File | null;
  keyFile: File | null;
  password: string;
  validating: boolean;
  validationResult: ValidateCompanyCsdResult | null;
  onCerChange: (file: File | null) => void;
  onKeyChange: (file: File | null) => void;
  onPasswordChange: (value: string) => void;
  onValidate: () => void;
  onSkipClear: () => void;
}

export const Step2CsdUpload: React.FC<Step2CsdProps> = ({
  cerFile,
  keyFile,
  password,
  validating,
  validationResult,
  onCerChange,
  onKeyChange,
  onPasswordChange,
  onValidate,
  onSkipClear,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  return (
    <div className="space-y-4 text-xs">
      <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
        <VortexFileInput
          label="Certificado Público (.cer)"
          accept=".cer"
          file={cerFile}
          onFileChange={onCerChange}
          hint="Opcional en el alta inicial; requerido antes de timbrar CFDI."
        />
        <VortexFileInput
          label="Llave Privada (.key)"
          accept=".key"
          file={keyFile}
          onFileChange={onKeyChange}
          hint="Formato PKCS#8 cifrado emitido por el SAT."
        />
      </div>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-3 items-end">
        <VortexInput
          label="Contraseña del CSD"
          type="password"
          size="sm"
          value={password}
          onChange={onPasswordChange}
          placeholder={t('Contraseña de la llave privada')}
        />
        <div className="flex gap-2">
          <VortexButton
            type="button"
            variant="secondary"
            size="sm"
            loading={validating}
            disabled={!cerFile || !keyFile || !password}
            onClick={onValidate}
          >
            Verificar Par CSD
          </VortexButton>
          {(cerFile || keyFile || password) && (
            <VortexButton type="button" variant="ghost" size="sm" onClick={onSkipClear}>
              Omitir CSD
            </VortexButton>
          )}
        </div>
      </div>
      {validationResult && (
        <div
          className="p-3 rounded-[4px] border space-y-1"
          style={{
            backgroundColor: tokens.bgSubtle,
            borderColor: validationResult.isValid ? tokens.semanticOkBorder : tokens.semanticCritBorder,
            color: tokens.textPrimary,
          }}
        >
          <div className="flex items-center justify-between">
            <span className="font-semibold">{t('Serie:')} {validationResult.serialNumber}</span>
            <VortexStatusBadge
              status={validationResult.isValid ? 'VALID' : 'ERROR'}
              labelOverride={validationResult.isValid ? 'Par Criptográfico Válido' : 'Inválido'}
              size="sm"
            />
          </div>
          <p className="text-[11px]" style={{ color: tokens.textMuted }}>
            {validationResult.message}
          </p>
        </div>
      )}
    </div>
  );
};

export const Step3OperationalProfile: React.FC<StepFormProps> = ({ form, onChange }) => (
  <div className="space-y-4 text-xs">
    <VortexSelect
      label="Perfil de Reglas de Negocio"
      size="sm"
      value={form.operationalProfile}
      onChange={(v) => onChange({ operationalProfile: v })}
      options={[
        { value: 'STANDARD', label: 'STANDARD — Operación Nacional Estándar' },
        { value: 'STRICT', label: 'STRICT — Doble Autorización y Validación Estricta' },
      ]}
    />
    <VortexCheckbox
      checked={form.seedOperationalCatalogs}
      onChange={(checked) => onChange({ seedOperationalCatalogs: checked })}
      label="Sembrar automáticamente catálogos operativos base"
      description="Inicializa bancos, cuentas contables, estatus, incidencias de nómina y tipos de unidad para la empresa."
    />
  </div>
);

export const Step4AdminRbacSetup: React.FC<StepFormProps> = ({ form, onChange }) => {
  const { t } = useVortexI18n();
  const admin = form.initialAdmin || {
    createNewUser: true,
    username: '',
    email: '',
    fullName: '',
    password: '',
    roleCode: 'SECURITY_ADMIN',
  };

  const patchAdmin = (patch: Partial<NonNullable<ProvisionCompanyPayload['initialAdmin']>>) => {
    onChange({ initialAdmin: { ...admin, ...patch } });
  };

  return (
    <div className="space-y-3 text-xs">
      <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
        <VortexSelect
          label="Modo de Administrador Inicial"
          size="sm"
          value={admin.createNewUser ? 'NEW' : 'EXISTING'}
          onChange={(v) => patchAdmin({ createNewUser: v === 'NEW' })}
          options={[
            { value: 'NEW', label: 'Crear usuario administrador nuevo' },
            { value: 'EXISTING', label: 'Vincular usuario existente por ID' },
          ]}
        />
        <VortexSelect
          label="Rol Asignado en la Empresa"
          size="sm"
          value={admin.roleCode}
          onChange={(v) => patchAdmin({ roleCode: v })}
          options={[
            { value: 'SECURITY_ADMIN', label: 'SECURITY_ADMIN (Administrador)' },
            { value: 'DIRECTOR_ALL', label: 'DIRECTOR_ALL (Dirección)' },
            { value: 'FLEET_MANAGER', label: 'FLEET_MANAGER (Flota)' },
          ]}
        />
      </div>

      {admin.createNewUser ? (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <VortexInput
            label={t('Nombre Completo')}
            size="sm"
            required
            value={admin.fullName || ''}
            onChange={(v) => patchAdmin({ fullName: v })}
          />
          <VortexInput
            label="Usuario (Login)"
            size="sm"
            required
            value={admin.username || ''}
            onChange={(v) => patchAdmin({ username: v.trim() })}
          />
          <VortexInput
            label={t('Correo Electrónico')}
            size="sm"
            required
            value={admin.email || ''}
            onChange={(v) => patchAdmin({ email: v.trim() })}
          />
          <VortexInput
            label="Contraseña Inicial (mín. 10 caracteres)"
            type="password"
            size="sm"
            required
            value={admin.password || ''}
            onChange={(v) => patchAdmin({ password: v })}
          />
        </div>
      ) : (
        <VortexInput
          label="ID del Usuario Existente"
          size="sm"
          required
          value={admin.existingUserId ? String(admin.existingUserId) : ''}
          onChange={(v) => patchAdmin({ existingUserId: Number(v) || undefined })}
        />
      )}
    </div>
  );
};

export interface Step5ReviewProps {
  form: ProvisionCompanyPayload;
  hasCsdFiles: boolean;
  result: CompanyProvisioningResult | null;
}

export const Step5ReviewAndResult: React.FC<Step5ReviewProps> = ({ form, hasCsdFiles, result }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  if (result) {
    return (
      <div className="space-y-3 text-xs">
        <div className="flex items-center justify-between p-3 rounded-[4px] border" style={{ backgroundColor: tokens.bgSubtle, borderColor: tokens.semanticOkBorder }}>
          <div>
            <p className="font-bold" style={{ color: tokens.textPrimary }}>
              Empresa #{result.company.id} · {result.company.businessName}
            </p>
            <p className="text-[11px]" style={{ color: tokens.textMuted }}>
              
              {t('RFC:')} {result.company.rfc} · Entorno: {result.company.environmentType} · Perfil: {result.operationalProfile}
            </p>
          </div>
          <VortexStatusBadge
            status={result.smokeTestPassed ? 'VALID' : 'ERROR'}
            labelOverride={result.smokeTestPassed ? 'Provisionada' : 'Error'}
            size="sm"
          />
        </div>
        <div className="space-y-1.5">
          {result.steps.map((s) => (
            <div
              key={s.stepKey}
              className="flex items-center justify-between px-3 py-2 rounded-[4px] border"
              style={{ borderColor: tokens.borderDefault, backgroundColor: tokens.bgSurface }}
            >
              <div>
                <p className="font-semibold" style={{ color: tokens.textPrimary }}>{s.title}</p>
                <p className="text-[11px]" style={{ color: tokens.textMuted }}>{s.detail}</p>
              </div>
              <VortexStatusBadge
                status={s.completed ? 'ACTIVE' : 'PENDING'}
                labelOverride={s.completed ? 'OK' : 'Pendiente'}
                size="sm"
              />
            </div>
          ))}
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-2 text-xs p-3 rounded-[4px] border" style={{ backgroundColor: tokens.bgSubtle, borderColor: tokens.borderDefault, color: tokens.textPrimary }}>
      <p><span className="font-semibold">Razón Social:</span> {form.businessName || '—'} ({form.companyCode || '—'})</p>
      <p><span className="font-semibold">RFC / Entorno:</span> {form.rfc || '—'} · {form.environmentType}</p>
      <p><span className="font-semibold">CSD:</span> {hasCsdFiles ? 'Se validará y guardará en el alta' : 'Pendiente (HasCsdInstalled = false)'}</p>
      <p><span className="font-semibold">Perfil y Catálogos:</span> {form.operationalProfile} · Sembrar catálogos: {form.seedOperationalCatalogs ? 'Sí' : 'No'}</p>
      <p><span className="font-semibold">Administrador Inicial:</span> {form.initialAdmin?.createNewUser ? form.initialAdmin.username || 'Nuevo usuario' : `Usuario ID ${form.initialAdmin?.existingUserId || '—'}`} ({form.initialAdmin?.roleCode || 'SECURITY_ADMIN'})</p>
    </div>
  );
};
