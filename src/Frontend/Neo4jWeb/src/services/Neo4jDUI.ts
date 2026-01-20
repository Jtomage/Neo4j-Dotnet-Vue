import NVL from '@neo4j-nvl/base'
import type { Node, Relationship } from '@neo4j-nvl/base'

export type GraphElementProperties = Record<string, unknown>;

export class Neo4jDUI {
  // List of internal NVL keys to ignore
  private readonly nvlKeys = new Set([
    // Shared keys
    'id',
    'caption',
    'color',
    'icon',
    'selected',
    'hovered',
    'type',
    // Node-specific keys
    'size',
    'pinned',
    'x',
    'y',
    'vx',
    'vy',
    'fx',
    'fy',
    // Relationship-specific keys
    'from',
    'to',
    'width',
  ])

  private _nvl: NVL

  constructor(nvl: NVL) {
    this._nvl = nvl
  }

  insertNode(node: Node): boolean {
    const properties = this.extractProperties(node);
    console.log("Insert Node properties", properties);
    return true;
  }

  insertRelationship(relationship: Relationship): boolean {}

  updateNode(node: Node): boolean {}

  updateRelationship(relationship: Relationship): boolean {}

  deleteNode(node: Node): boolean {}

  deleteRelationship(relationship: Relationship): boolean {}

  private extractProperties(entity: Node | Relationship): GraphElementProperties {
    const customProperties = Object.entries(entity).reduce<GraphElementProperties>(
      (acc, [key, value]) => {
        // Check if the key is NOT in the reserved set
        if (!this.nvlKeys.has(key as keyof Node)) {
          acc[key] = value
        }
        return acc
      },
      {},
    )
    return customProperties;
  }
}
