import React from 'react';
import { Search, Plus, Eye, ThumbsUp } from 'lucide-react';
import { ServiceDeskKnowledgeArticleDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexInput,
} from '../../components/vortex';

interface ServiceDeskKnowledgeTabProps {
  articles: ServiceDeskKnowledgeArticleDto[];
  searchQuery: string;
  setSearchQuery: (q: string) => void;
  onNewArticleClick: () => void;
  onVoteArticle: (articleId: number) => void;
}

export const ServiceDeskKnowledgeTab: React.FC<ServiceDeskKnowledgeTabProps> = ({
  articles,
  searchQuery,
  setSearchQuery,
  onNewArticleClick,
  onVoteArticle,
}) => (
  <div className="space-y-4">
    <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-3">
      <div>
        <h2 className="text-lg font-semibold">Base de Conocimiento & Solución Rápida</h2>
        <p className="text-xs text-[color:var(--vtx-textMuted)]">
          Manuales de usuario, instructivos de configuración de hardware y solución a errores conocidos.
        </p>
      </div>

      <div className="flex items-center gap-2">
        <VortexInput
          size="sm"
          leadingIcon={Search}
          placeholder="Buscar artículos o palabras clave..."
          value={searchQuery}
          onChange={(val) => setSearchQuery(val)}
          className="w-64"
        />

        <VortexButton
          variant="primary"
          size="sm"
          icon={Plus}
          onClick={onNewArticleClick}
        >
          Nuevo Artículo
        </VortexButton>
      </div>
    </div>

    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      {articles.map((art) => (
        <div
          key={art.id}
          className="p-4 rounded-xl bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] hover:border-[color:var(--vtx-semanticCryoBorder)] transition-all flex flex-col justify-between space-y-3"
        >
          <div>
            <div className="flex items-center justify-between">
              <span className="font-mono text-xs font-bold text-[color:var(--vtx-semanticCryoText)]">
                {art.articleCode}
              </span>
              <VortexStatusBadge status="INFO" labelOverride={art.systemModuleCategory} />
            </div>

            <h3 className="font-bold text-sm mt-2 text-[var(--vtx-textPrimary)]">{art.title}</h3>

            <div className="mt-2 text-xs text-[color:var(--vtx-textMuted)] line-clamp-4 bg-[color:var(--vtx-bgElevated)] p-2.5 rounded-lg font-mono">
              {art.contentMarkdown}
            </div>
          </div>

          <div className="flex items-center justify-between text-xs text-[color:var(--vtx-textMuted)] pt-2 border-t border-[color:var(--vtx-borderDefault)]">
            <div className="flex items-center gap-3">
              <span className="flex items-center gap-1">
                <Eye className="w-3.5 h-3.5" /> {art.totalViewsCount}
              </span>
              <span className="flex items-center gap-1 font-semibold text-[color:var(--vtx-semanticOkText)]">
                <ThumbsUp className="w-3.5 h-3.5" /> {art.helpfulVotesCount}
              </span>
            </div>

            <VortexButton
              size="sm"
              variant="ghost"
              icon={ThumbsUp}
              onClick={() => onVoteArticle(art.id)}
            >
              Me sirvió
            </VortexButton>
          </div>
        </div>
      ))}
      {articles.length === 0 && (
        <div className="col-span-full text-center py-12 text-[color:var(--vtx-textMuted)] italic text-sm">
          No hay artículos de conocimiento registrados con ese criterio de búsqueda.
        </div>
      )}
    </div>
  </div>
);
