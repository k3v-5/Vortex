import React from 'react';
import { getActiveCompanyId } from '../api/client';
import { TripTrackingView } from './TripTrackingView';

export interface TripLogisticsTrackingManagementViewProps {
  companyId?: number;
}

export const TripLogisticsTrackingManagementView: React.FC<TripLogisticsTrackingManagementViewProps> = ({
  companyId = getActiveCompanyId(),
}) => <TripTrackingView companyId={companyId} initialWorkspace="logistics" />;

export default TripLogisticsTrackingManagementView;
