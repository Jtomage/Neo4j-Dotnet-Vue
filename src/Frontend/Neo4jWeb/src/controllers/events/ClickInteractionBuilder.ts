import NVL, { type HitTargets, type Node, type Relationship } from '@neo4j-nvl/base'
import { ClickInteraction } from '@neo4j-nvl/interaction-handlers'

export class ClickInteractionBuilder {
  private _ci: ClickInteraction

  get clickInteraction(): ClickInteraction {
    return this._ci
  }

  public constructor(nvl: NVL) {
    this._ci = new ClickInteraction(nvl)
  }

  public initialized(): boolean {
    this.addOnNodeClick()

    return true
  }

  private addOnNodeClick(): void {
    this._ci.updateCallback('onNodeClick', (n: Node, hitTargets: HitTargets) => {
      console.log('onNodeClick', n, hitTargets)
    })
  }

  private addOnRelationshipClick(): void {
    this._ci.updateCallback('onRelationshipClick', (r: Relationship, hitTargets: HitTargets) => {
      console.log('onRelationsipClick', r, hitTargets)
    })
  }
}
