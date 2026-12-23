import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import { AlertTriangle, Printer } from 'lucide-react';
import type {
  CreateArchiveLocationPayload,
  IssueUncontrolledCopyPayload,
  GrantDocumentPermissionPayload,
} from '../../types/modular-engine';

interface VaultModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateArchiveLocationPayload;
  onChange: (form: CreateArchiveLocationPayload) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export function VaultModal({ isOpen, onClose, form, onChange, onSubmit }: VaultModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Bóveda o Ubicación de Archivo ISO"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código de Ubicación"
            required
            placeholder={t('Ej. BOV-CENTRAL-01')}
            value={form.locationCode}
            onChange={(val) => onChange({ ...form, locationCode: val })}
          />
          <VortexInput
            label="Nombre de la Bóveda"
            required
            placeholder={t('Ej. Bóveda Primaria de Expedientes')}
            value={form.locationName}
            onChange={(val) => onChange({ ...form, locationName: val })}
          />
        </div>

        <VortexInput
          label="Descripción o Criterio de Conservación"
          placeholder={t('Ej. Expedientes maestros de calidad y certificaciones originales')}
          value={form.description}
          onChange={(val) => onChange({ ...form, description: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Edificio / Inmueble"
            value={form.physicalBuilding}
            onChange={(val) => onChange({ ...form, physicalBuilding: val })}
          />
          <VortexInput
            label="Rack / Estante"
            value={form.rackOrVaultShelf}
            onChange={(val) => onChange({ ...form, rackOrVaultShelf: val })}
          />
        </div>

        <VortexCheckbox
          label="Almacenamiento Cloud / Bucket Digital"
          checked={form.isCloudStorage}
          onChange={(checked) => onChange({ ...form, isCloudStorage: checked })}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Bóveda
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface IssueCopyModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: IssueUncontrolledCopyPayload;
  onChange: (form: IssueUncontrolledCopyPayload) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export function IssueCopyModal({ isOpen, onClose, form, onChange, onSubmit }: IssueCopyModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Emisión de Copia Impresa No Controlada')}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg text-xs text-[var(--vtx-semanticWarnText)] flex items-start gap-2">
          <AlertTriangle className="w-4 h-4 shrink-0 mt-0.5" />
          <div>
            <p className="font-semibold">Control Normativo ISO 9001 § 7.5.3</p>
            <p>Toda copia impresa se marcará automáticamente con una leyenda indeleble de marca de agua y firma criptográfica Control ligada al solicitante.</p>
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código del Documento"
            required
            value={form.documentCode}
            onChange={(val) => onChange({ ...form, documentCode: val })}
            className="font-mono"
          />
          <VortexInput
            label="Número de Copias"
            type="number"
            min="1"
            max="10"
            required
            value={form.copiesIssued}
            onChange={(val) => onChange({ ...form, copiesIssued: Number(val) || 1 })}
          />
        </div>

        <VortexInput
          label="Título del Documento"
          required
          value={form.documentTitle}
          onChange={(val) => onChange({ ...form, documentTitle: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Nombre del Solicitante"
            required
            placeholder={t('Ej. Ing. Carlos Mendoza')}
            value={form.requesterName}
            onChange={(val) => onChange({ ...form, requesterName: val })}
          />
          <VortexInput
            label={t('Departamento')}
            required
            value={form.departmentName}
            onChange={(val) => onChange({ ...form, departmentName: val })}
          />
        </div>

        <VortexInput
          label="Justificación / Propósito del Uso Físico"
          value={form.purposeReason}
          onChange={(val) => onChange({ ...form, purposeReason: val })}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" icon={Printer}>
            Generar y Sellar Copia
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface GrantPermModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: GrantDocumentPermissionPayload;
  onChange: (form: GrantDocumentPermissionPayload) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export function GrantPermModal({ isOpen, onClose, form, onChange, onSubmit }: GrantPermModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Otorgar Permiso de Acceso y Aprobación SGC"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Login de Usuario"
            required
            placeholder="Ej. lmendez"
            value={form.userLogin}
            onChange={(val) => onChange({ ...form, userLogin: val })}
            className="font-mono"
          />
          <VortexInput
            label={t('Nombre Completo')}
            required
            placeholder="Ej. Laura Méndez García"
            value={form.userFullName}
            onChange={(val) => onChange({ ...form, userFullName: val })}
          />
        </div>

        <VortexInput
          label="Departamento / Área de Autoridad"
          placeholder={t('Ej. Calidad & Procesos')}
          value={form.departmentName || ''}
          onChange={(val) => onChange({ ...form, departmentName: val })}
        />

        <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderDefault)] flex flex-col">
          <VortexCheckbox
            label="Consulta y Lectura de Documentos Vigentes"
            checked={form.canRead}
            onChange={(checked) => onChange({ ...form, canRead: checked })}
          />
          <VortexCheckbox
            label="Descarga de Documentos en Formato PDF Oficial"
            checked={form.canDownloadPdf}
            onChange={(checked) => onChange({ ...form, canDownloadPdf: checked })}
          />
          <VortexCheckbox
            label="Facultad para Solicitar Impresiones Físicas"
            checked={form.canRequestPrintedCopy}
            onChange={(checked) => onChange({ ...form, canRequestPrintedCopy: checked })}
          />
          <VortexCheckbox
            label="Revisión Técnica y Aprobación de Liberación de Documentos"
            checked={form.canApproveOrReview}
            onChange={(checked) => onChange({ ...form, canApproveOrReview: checked })}
          />
          <VortexCheckbox
            label="Autorización Especial para Tarifas y Pricing con Descuento"
            checked={form.hasPricingAccess}
            onChange={(checked) => onChange({ ...form, hasPricingAccess: checked })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Otorgar Privilegios
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
