import NVL from '@neo4j-nvl/base'
import type { Node, Relationship, HitTargets } from '@neo4j-nvl/base'
import {
  ClickInteraction,
  DragNodeInteraction,
  HoverInteraction,
  PanInteraction,
  ZoomInteraction,
} from '@neo4j-nvl/interaction-handlers'

export class GraphData {
  private _nvl: NVL

  get NVL(): NVL {
    return this._nvl
  }

  public constructor(nvl: NVL) {
    this._nvl = nvl
  }

  initialize(): void {
    this.addClickInteraction()
    this.addDragNodeInteraction()
    this.addHoverInteraction()
    this.addPanInteraction()
    this.addZoomInteraction()
  }

  private addClickInteraction(): void {
    const ci = new ClickInteraction(this._nvl, {selectOnClick: true})

    // Node Click
    ci.updateCallback('onNodeClick', (n: Node, hitElem: HitTargets) => {
      console.log('onNodeClick clicked', n, hitElem)
    })
    ci.updateCallback('onNodeDoubleClick', (n: Node, hitElem: HitTargets) => {
      console.log('Node Double Click', n, hitElem)
    })
    ci.updateCallback('onNodeRightClick', (n: Node, hitElem: HitTargets) => {
      console.log('Node Right Click', n, hitElem)
    })

    // Relationship Click
    ci.updateCallback('onRelationshipClick', (r: Relationship) => {
      console.log('Relationship Click', r)
    })
    ci.updateCallback('onRelationshipDoubleClick', (r: Relationship) => {
      console.log('Relationship Double Click', r)
    })
    ci.updateCallback('onRelationshipRightClick', (r: Relationship) => {
      console.log('Relationship Double Click', r)
    })
  }

  private addDragNodeInteraction(): void {
    new DragNodeInteraction(this._nvl)
  }

  private addHoverInteraction(): void {
    new HoverInteraction(this._nvl)
  }

  private addPanInteraction(): void {
    new PanInteraction(this._nvl)
  }

  private addZoomInteraction(): void {
    new ZoomInteraction(this._nvl)
  }
}
