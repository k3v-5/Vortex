import React, { useState } from 'react';
import { CheckCircle2, PlusCircle } from 'lucide-react';
import { api } from '../../api/client';
import { VortexButton, VortexModal, useVortexTheme, useVortexI18n } from '../../components/vortex';
import type {
  CompanyProvisioningResult,
  ProvisionCompanyPayload,
  ValidateCompanyCsdResult,
} from '../../types/modular-engine';
import {
  Step1FiscalIdentity,
  Step2CsdUpload,
  Step3OperationalProfile,
  Step4AdminRbacSetup,
  Step5ReviewAndResult,
} from './CompanyProvisioningSteps';

const STEP_LABELS = ['Fiscal y Entorno', 'CSD (.cer/.key)', 'Perfil y Catálogos', 'Administrador', 'Confirmar'];

const readFileBase64 = (file: File): Promise<string> =>
  new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => {
      const raw = typeof reader.result === 'string' ? reader.result : '';
      const idx = raw.indexOf(',');
      resolve(idx >= 0 ? raw.slice(idx + 1) : raw);
    };
    reader.onerror = () => reject(new Error(`No se pudo leer el archivo ${file.name}`));
    reader.readAsDataURL(file);
  });

const initialFormState = (): ProvisionCompanyPayload => ({
  businessName: '',
  tradeName: '',
  rfc: '',
  companyCode: '',
  taxRegime: '601',
  fiscalStreet: '',
  exteriorNumber: '',
  colony: '',
  municipality: '',
  state: '',
  postalCode: '64000',
  sctGeneralPermitNumber: '',
  primaryContactEmail: '',
  primaryContactPhone: '',
  invoiceSeries: 'A',
  cartaPorteSeries: 'CP',
  isDemo: false,
  environmentType: 'Production',
  operationalProfile: 'STANDARD',
  seedOperationalCatalogs: true,
  initialAdmin: {
    createNewUser: true,
    username: '',
    email: '',
    fullName: '',
    password: '',
    roleCode: 'SECURITY_ADMIN',
  },
});

export interface CompanyProvisioningWizardModalProps {
  onClose: () => void;
  onProvisioned: (result: CompanyProvisioningResult) => void;
}

export const CompanyProvisioningWizardModal: React.FC<CompanyProvisioningWizardModalProps> = ({
  onClose,
  onProvisioned,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [step, setStep] = useState(0);
  const [form, setForm] = useState<ProvisionCompanyPayload>(initialFormState);
  const [cerFile, setCerFile] = useState<File | null>(null);
  const [keyFile, setKeyFile] = useState<File | null>(null);
  const [csdPassword, setCsdPassword] = useState('');
  const [csdResult, setCsdResult] = useState<ValidateCompanyCsdResult | null>(null);
  const [validatingCsd, setValidatingCsd] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [provisionResult, setProvisionResult] = useState<CompanyProvisioningResult | null>(null);

  const patchForm = (patch: Partial<ProvisionCompanyPayload>) => {
    setForm((prev) => ({ ...prev, ...patch }));
  };

  const handleValidateCsd = async () => {
    if (!cerFile || !keyFile || !csdPassword) return;
    setErrorMsg(null);
    setValidatingCsd(true);
    try {
      const [cerBase64, keyBase64] = await Promise.all([readFileBase64(cerFile), readFileBase64(keyFile)]);
      const res = await api.validateEnterpriseCompanyCsd({
        rfc: form.rfc,
        cerBase64,
        keyBase64,
        password: csdPassword,
      });
      setCsdResult(res);
    } catch (err: unknown) {
      setCsdResult(null);
      setErrorMsg(err instanceof Error ? err.message : 'Error al verificar CSD.');
    } finally {
      setValidatingCsd(false);
    }
  };

  const handleProvision = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg(null);
    setSubmitting(true);
    try {
      let payload: ProvisionCompanyPayload = { ...form };
      if (cerFile && keyFile && csdPassword) {
        const [cerBase64, keyBase64] = await Promise.all([readFileBase64(cerFile), readFileBase64(keyFile)]);
        payload = { ...payload, cerBase64, keyBase64, csdPassword };
      }
      const result = await api.provisionEnterpriseCompany(payload);
      setProvisionResult(result);
      onProvisioned(result);
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al provisionar la empresa.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Alta Integral de Empresa')}
      subtitle={t('Asistente transaccional de 5 pasos: datos fiscales, CSD, perfil de reglas, catálogos y administrador.')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={handleProvision} className="space-y-4">
        <div className="grid grid-cols-5 gap-1.5 text-[11px]">
          {STEP_LABELS.map((label, idx) => (
            <div
              key={label}
              className="px-2 py-1.5 rounded-[4px] border text-center font-medium truncate"
              style={{
                backgroundColor: idx === step ? tokens.accentPrimary : tokens.bgSubtle,
                color: idx === step ? tokens.accentPrimaryFg : tokens.textMuted,
                borderColor: idx === step ? tokens.accentPrimary : tokens.borderDefault,
              }}
            >
              {idx + 1}. {label}
            </div>
          ))}
        </div>

        {errorMsg && (
          <div
            className="p-2.5 rounded-[4px] border text-xs"
            style={{
              backgroundColor: tokens.semanticCritBg,
              borderColor: tokens.semanticCritBorder,
              color: tokens.semanticCritText,
            }}
          >
            {errorMsg}
          </div>
        )}

        {step === 0 && <Step1FiscalIdentity form={form} onChange={patchForm} />}
        {step === 1 && (
          <Step2CsdUpload
            cerFile={cerFile}
            keyFile={keyFile}
            password={csdPassword}
            validating={validatingCsd}
            validationResult={csdResult}
            onCerChange={(f) => { setCerFile(f); setCsdResult(null); }}
            onKeyChange={(f) => { setKeyFile(f); setCsdResult(null); }}
            onPasswordChange={(p) => { setCsdPassword(p); setCsdResult(null); }}
            onValidate={handleValidateCsd}
            onSkipClear={() => { setCerFile(null); setKeyFile(null); setCsdPassword(''); setCsdResult(null); }}
          />
        )}
        {step === 2 && <Step3OperationalProfile form={form} onChange={patchForm} />}
        {step === 3 && <Step4AdminRbacSetup form={form} onChange={patchForm} />}
        {step === 4 && (
          <Step5ReviewAndResult
            form={form}
            hasCsdFiles={Boolean(cerFile && keyFile && csdPassword)}
            result={provisionResult}
          />
        )}

        <div className="flex justify-between items-center pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            size="sm"
            disabled={submitting}
            onClick={step === 0 || provisionResult ? onClose : () => setStep((s) => Math.max(0, s - 1))}
          >
            {provisionResult ? 'Cerrar' : step === 0 ? 'Cancelar' : 'Anterior'}
          </VortexButton>

          {!provisionResult && (
            <div className="flex gap-2">
              {step < 4 ? (
                <VortexButton
                  type="button"
                  variant="primary"
                  size="sm"
                  onClick={() => { setErrorMsg(null); setStep((s) => Math.min(4, s + 1)); }}
                >
                  Siguiente
                </VortexButton>
              ) : (
                <VortexButton type="submit" variant="primary" size="sm" loading={submitting} icon={PlusCircle}>
                  Provisionar Empresa
                </VortexButton>
              )}
            </div>
          )}

          {provisionResult && (
            <VortexButton type="button" variant="primary" size="sm" onClick={onClose} icon={CheckCircle2}>
              Finalizar
            </VortexButton>
          )}
        </div>
      </form>
    </VortexModal>
  );
};
