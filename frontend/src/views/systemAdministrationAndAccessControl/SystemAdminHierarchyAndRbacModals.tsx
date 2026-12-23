import React from 'react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateSystemModuleCommand,
  CreateSecurityProfileCommand,
  CreateScreenPonderationCommand,
} from './types';

interface SystemAdminHierarchyAndRbacModalsProps {
  isModuleModalOpen: boolean;
  setIsModuleModalOpen: (open: boolean) => void;
  moduleForm: CreateSystemModuleCommand;
  setModuleForm: React.Dispatch<React.SetStateAction<CreateSystemModuleCommand>>;
  handleCreateModule: (e: React.FormEvent) => Promise<void>;

  isProfileModalOpen: boolean;
  setIsProfileModalOpen: (open: boolean) => void;
  profileForm: CreateSecurityProfileCommand;
  setProfileForm: React.Dispatch<React.SetStateAction<CreateSecurityProfileCommand>>;
  handleCreateProfile: (e: React.FormEvent) => Promise<void>;

  isPonderationModalOpen: boolean;
  setIsPonderationModalOpen: (open: boolean) => void;
  ponderationForm: CreateScreenPonderationCommand;
  setPonderationForm: React.Dispatch<React.SetStateAction<CreateScreenPonderationCommand>>;
  handleCreatePonderation: (e: React.FormEvent) => Promise<void>;
}

export const SystemAdminHierarchyAndRbacModals: React.FC<SystemAdminHierarchyAndRbacModalsProps> = ({
  isModuleModalOpen,
  setIsModuleModalOpen,
  moduleForm,
  setModuleForm,
  handleCreateModule,
  isProfileModalOpen,
  setIsProfileModalOpen,
  profileForm,
  setProfileForm,
  handleCreateProfile,
  isPonderationModalOpen,
  setIsPonderationModalOpen,
  ponderationForm,
  setPonderationForm,
  handleCreatePonderation,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isModuleModalOpen}
        onClose={() => setIsModuleModalOpen(false)}
        title="Registrar Módulo en la Jerarquía"
      >
        <form onSubmit={handleCreateModule} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código del Módulo"
              value={moduleForm.moduleCode}
              onChange={(val) => setModuleForm({ ...moduleForm, moduleCode: val })}
              placeholder="MOD-FLEET-TRACK"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nombre del Módulo"
              value={moduleForm.displayName}
              onChange={(val) => setModuleForm({ ...moduleForm, displayName: val })}
              placeholder="Telemetría de Flota"
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Descripción del Módulo"
            value={moduleForm.description || ''}
            onChange={(val) => setModuleForm({ ...moduleForm, description: val })}
            placeholder={t('Monitoreo satelital y despacho...')}
          />
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Ruta de Navegación (SPA)"
              value={moduleForm.navigationPath || ''}
              onChange={(val) => setModuleForm({ ...moduleForm, navigationPath: val })}
              placeholder="/fleet-telemetry"
            />
            <div>
              <label className="block text-xs font-medium mb-1">{t('Clasificación')}</label>
              <VortexSelect
                size="sm"
                className="w-full"
                value={moduleForm.classification}
                onChange={(val) => setModuleForm({ ...moduleForm, classification: val })}
              >
                <option value="CORE_OPERATIVO">CORE_OPERATIVO</option>
                <option value="ADMINISTRATIVO">ADMINISTRATIVO</option>
                <option value="FINANCIERO">FINANCIERO</option>
                <option value="SEGURIDAD">SEGURIDAD</option>
              </VortexSelect>
            </div>
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Puntos de Ponderación"
              value={moduleForm.ponderationPoints.toString()}
              onChange={(val) => setModuleForm({ ...moduleForm, ponderationPoints: parseInt(val, 10) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Orden de Despliegue"
              value={moduleForm.displayOrder.toString()}
              onChange={(val) => setModuleForm({ ...moduleForm, displayOrder: parseInt(val, 10) || 0 })}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsModuleModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Módulo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isProfileModalOpen}
        onClose={() => setIsProfileModalOpen(false)}
        title={t('Crear Perfil de Seguridad RBAC')}
      >
        <form onSubmit={handleCreateProfile} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código de Perfil"
              value={profileForm.profileCode}
              onChange={(val) => setProfileForm({ ...profileForm, profileCode: val })}
              placeholder="ROL_AUDITOR"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nombre del Rol / Perfil"
              value={profileForm.profileName}
              onChange={(val) => setProfileForm({ ...profileForm, profileName: val })}
              placeholder={t('Auditor Interno de Operaciones')}
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Descripción del Perfil"
            value={profileForm.description || ''}
            onChange={(val) => setProfileForm({ ...profileForm, description: val })}
            placeholder="Supervisión integral de expedientes..."
          />
          <div>
            <label className="block text-xs font-medium mb-1">Nivel de Seguridad</label>
            <VortexSelect
              size="sm"
              className="w-full"
              value={profileForm.securityLevel}
              onChange={(val) => setProfileForm({ ...profileForm, securityLevel: val })}
            >
              <option value="NIVEL_1_GERENCIAL">NIVEL_1_GERENCIAL</option>
              <option value="NIVEL_2_SUPERVISOR">NIVEL_2_SUPERVISOR</option>
              <option value="NIVEL_3_OPERATIVO">NIVEL_3_OPERATIVO</option>
              <option value="NIVEL_4_AUDITOR">NIVEL_4_AUDITOR</option>
            </VortexSelect>
          </div>
          <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexCheckbox
              checked={profileForm.canAuthorizeExpenses}
              onChange={(checked) => setProfileForm({ ...profileForm, canAuthorizeExpenses: checked })}
              label="Autoriza Gastos de Viaje y Maniobras"
            />
            <VortexCheckbox
              checked={profileForm.canModifyAgreements}
              onChange={(checked) => setProfileForm({ ...profileForm, canModifyAgreements: checked })}
              label="Modifica Convenios Comerciales y Tarifas"
            />
            <VortexCheckbox
              checked={profileForm.canCancelInvoices}
              onChange={(checked) => setProfileForm({ ...profileForm, canCancelInvoices: checked })}
              label="Facultad para Cancelación Fiscal de CFDI"
            />
            <VortexCheckbox
              checked={profileForm.isRestrictedToAssignedBranch}
              onChange={(checked) => setProfileForm({ ...profileForm, isRestrictedToAssignedBranch: checked })}
              label="Restringido a Sucursal Asignada"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsProfileModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Perfil
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isPonderationModalOpen}
        onClose={() => setIsPonderationModalOpen(false)}
        title={t('Asignar Ponderación y Criticidad Operativa')}
      >
        <form onSubmit={handleCreatePonderation} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Referencia de Pantalla"
              value={ponderationForm.screenReference}
              onChange={(val) => setPonderationForm({ ...ponderationForm, screenReference: val })}
              placeholder="Despacho_Trafico"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nombre de la Opción de Menú"
              value={ponderationForm.menuOptionName}
              onChange={(val) => setPonderationForm({ ...ponderationForm, menuOptionName: val })}
              placeholder="Tablero de Despacho Operativo"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Rama Superior (Padre)"
              value={ponderationForm.menuParentName}
              onChange={(val) => setPonderationForm({ ...ponderationForm, menuParentName: val })}
              placeholder="Operaciones de Flota"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Rama Raíz (Abuelo)"
              value={ponderationForm.menuGrandparentName}
              onChange={(val) => setPonderationForm({ ...ponderationForm, menuGrandparentName: val })}
              placeholder="Logística Vortex"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Puntos de Ponderación"
              value={ponderationForm.ponderationPoints.toString()}
              onChange={(val) => setPonderationForm({ ...ponderationForm, ponderationPoints: parseInt(val, 10) || 0 })}
              ruleType="DECIMAL"
            />
            <div>
              <label className="block text-xs font-medium mb-1">Nivel de Riesgo Operativo</label>
              <VortexSelect
                size="sm"
                className="w-full"
                value={ponderationForm.operationalRiskLevel}
                onChange={(val) => setPonderationForm({ ...ponderationForm, operationalRiskLevel: val })}
              >
                <option value="BAJO">BAJO</option>
                <option value="MEDIO">MEDIO</option>
                <option value="ALTO">ALTO</option>
                <option value="CRITICO">CRÍTICO</option>
              </VortexSelect>
            </div>
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Área Funcional"
              value={ponderationForm.functionalArea}
              onChange={(val) => setPonderationForm({ ...ponderationForm, functionalArea: val })}
              placeholder="LOGISTICA_Y_TRAFICO"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Responsable Operativo"
              value={ponderationForm.responsiblePerson}
              onChange={(val) => setPonderationForm({ ...ponderationForm, responsiblePerson: val })}
              placeholder={t('Coordinador de Tráfico')}
              ruleType="REQUIRED"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsPonderationModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Ponderación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
