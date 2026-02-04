import type { NeoNode, NeoRelationship } from '@/models'

export interface DetailsCardProps {
  entity: NeoNode | NeoRelationship | undefined
}

export interface DetailsCardEmit {
  dataChanged: []
  cancelled: []
}
