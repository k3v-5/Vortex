import React from 'react';
import { AutomatedReportsBiScheduleAndAsyncModals } from './AutomatedReportsBiScheduleAndAsyncModals';
import { AutomatedReportsBiGroupAndMetricModals } from './AutomatedReportsBiGroupAndMetricModals';
import { useAutomatedReportsBiOperations } from './useAutomatedReportsBiOperations';

type OperationsReturn = ReturnType<typeof useAutomatedReportsBiOperations>;

interface AutomatedReportsBiModalsProps {
  operations: OperationsReturn;
}

export const AutomatedReportsBiModals: React.FC<AutomatedReportsBiModalsProps> = ({ operations }) => {
  return (
    <>
      <AutomatedReportsBiScheduleAndAsyncModals
        showScheduleModal={operations.showScheduleModal}
        setShowScheduleModal={operations.setShowScheduleModal}
        newScheduleCode={operations.newScheduleCode}
        setNewScheduleCode={operations.setNewScheduleCode}
        newScheduleName={operations.newScheduleName}
        setNewScheduleName={operations.setNewScheduleName}
        newScheduleType={operations.newScheduleType}
        setNewScheduleType={operations.setNewScheduleType}
        newScheduleFormat={operations.newScheduleFormat}
        setNewScheduleFormat={operations.setNewScheduleFormat}
        newScheduleFreq={operations.newScheduleFreq}
        setNewScheduleFreq={operations.setNewScheduleFreq}
        newScheduleTime={operations.newScheduleTime}
        setNewScheduleTime={operations.setNewScheduleTime}
        newScheduleEmail={operations.newScheduleEmail}
        setNewScheduleEmail={operations.setNewScheduleEmail}
        newScheduleDesc={operations.newScheduleDesc}
        setNewScheduleDesc={operations.setNewScheduleDesc}
        handleCreateSchedule={operations.handleCreateSchedule}
        showAsyncModal={operations.showAsyncModal}
        setShowAsyncModal={operations.setShowAsyncModal}
        newAsyncIdentifier={operations.newAsyncIdentifier}
        setNewAsyncIdentifier={operations.setNewAsyncIdentifier}
        newAsyncTitle={operations.newAsyncTitle}
        setNewAsyncTitle={operations.setNewAsyncTitle}
        newAsyncUser={operations.newAsyncUser}
        setNewAsyncUser={operations.setNewAsyncUser}
        newAsyncFormat={operations.newAsyncFormat}
        setNewAsyncFormat={operations.setNewAsyncFormat}
        handleEnqueueAsync={operations.handleEnqueueAsync}
      />

      <AutomatedReportsBiGroupAndMetricModals
        showGroupModal={operations.showGroupModal}
        setShowGroupModal={operations.setShowGroupModal}
        newGroupCode={operations.newGroupCode}
        setNewGroupCode={operations.setNewGroupCode}
        newGroupName={operations.newGroupName}
        setNewGroupName={operations.setNewGroupName}
        newGroupArea={operations.newGroupArea}
        setNewGroupArea={operations.setNewGroupArea}
        newGroupDesc={operations.newGroupDesc}
        setNewGroupDesc={operations.setNewGroupDesc}
        handleCreateGroup={operations.handleCreateGroup}
        showMetricModal={operations.showMetricModal}
        setShowMetricModal={operations.setShowMetricModal}
        newMetricCode={operations.newMetricCode}
        setNewMetricCode={operations.setNewMetricCode}
        newMetricName={operations.newMetricName}
        setNewMetricName={operations.setNewMetricName}
        newMetricCat={operations.newMetricCat}
        setNewMetricCat={operations.setNewMetricCat}
        newMetricFormula={operations.newMetricFormula}
        setNewMetricFormula={operations.setNewMetricFormula}
        newMetricUnit={operations.newMetricUnit}
        setNewMetricUnit={operations.setNewMetricUnit}
        newMetricTarget={operations.newMetricTarget}
        setNewMetricTarget={operations.setNewMetricTarget}
        handleCreateMetric={operations.handleCreateMetric}
        showBiQueryModal={operations.showBiQueryModal}
        setShowBiQueryModal={operations.setShowBiQueryModal}
        biCategory={operations.biCategory}
        setBiCategory={operations.setBiCategory}
        biUserPrompt={operations.biUserPrompt}
        setBiUserPrompt={operations.setBiUserPrompt}
        handleExecuteBiQuery={operations.handleExecuteBiQuery}
      />
    </>
  );
};
