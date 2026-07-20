import React from 'react';
import type { RequestDebugInfo } from '../../api/errorMessage';

interface NetworkErrorCardProps {
  title?: string;
  info: RequestDebugInfo;
}

const Row: React.FC<{ label: string; value?: string | number }> = ({ label, value }) => {
  if (typeof value === 'undefined' || value === null || value === '') {
    return null;
  }

  return (
    <div className="network-error-row">
      <span className="network-error-label">{label}</span>
      <span className="network-error-value">{String(value)}</span>
    </div>
  );
};

export const NetworkErrorCard: React.FC<NetworkErrorCardProps> = ({
  title = 'Detalhes do erro de rede',
  info,
}) => {
  return (
    <div className="network-error-card" role="alert">
      <h4 className="network-error-title">{title}</h4>
      <p className="network-error-message">{info.message}</p>

      <Row label="Metodo" value={info.method} />
      <Row label="URL" value={info.url} />
      <Row label="Online" value={info.online} />
      <Row label="Codigo" value={info.code} />
      <Row label="HTTP" value={info.status} />
      <Row label="Status" value={info.statusText} />
      <Row label="Timeout (ms)" value={info.timeoutMs} />
      <Row label="User Agent" value={info.userAgent} />
      <Row label="Body enviado" value={info.requestBody} />
      <Row label="Body resposta" value={info.responseBody} />
    </div>
  );
};
